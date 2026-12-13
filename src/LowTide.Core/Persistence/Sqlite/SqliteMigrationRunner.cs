using Microsoft.Data.Sqlite;
using System.Data;
using System.Globalization;
using System.Reflection;

namespace LowTide.Core.Persistence.Sqlite;

/// <summary>Applies ordered SQL migrations embedded in the LowTide.Core assembly.</summary>
public sealed class SqliteMigrationRunner
{
    private const string ResourceMarker = ".Persistence.Sqlite.Migrations.";
    private readonly Assembly _assembly;

    public SqliteMigrationRunner()
        : this(typeof(SqliteMigrationRunner).Assembly)
    {
    }

    internal SqliteMigrationRunner(Assembly assembly)
    {
        _assembly = assembly ?? throw new ArgumentNullException(nameof(assembly));
    }

    /// <summary>
    /// Applies each unapplied migration in its own transaction and returns the IDs
    /// applied by this call. Re-running the method is safe.
    /// </summary>
    public async Task<IReadOnlyList<string>> ApplyAsync(
        SqliteConnection connection,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (connection.State != ConnectionState.Open)
        {
            throw new InvalidOperationException("The SQLite connection must be open before migrations are applied.");
        }

        await SqliteDatabase.ConfigureAsync(connection, cancellationToken).ConfigureAwait(false);
        await EnsureMigrationTableAsync(connection, cancellationToken).ConfigureAwait(false);

        var applied = await ReadAppliedMigrationIdsAsync(connection, cancellationToken).ConfigureAwait(false);
        var newlyApplied = new List<string>();

        foreach (var migration in DiscoverMigrations())
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (applied.Contains(migration.Id))
            {
                continue;
            }

            var sql = ReadMigrationSql(migration.ResourceName);
            using var transaction = connection.BeginTransaction();

            await using (var migrationCommand = connection.CreateCommand())
            {
                migrationCommand.Transaction = transaction;
                migrationCommand.CommandText = sql;
                await migrationCommand.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }

            await using (var recordCommand = connection.CreateCommand())
            {
                recordCommand.Transaction = transaction;
                recordCommand.CommandText = """
                    INSERT INTO schema_migrations (migration_id, applied_at_utc)
                    VALUES ($migration_id, $applied_at_utc);
                    """;
                recordCommand.Parameters.AddWithValue("$migration_id", migration.Id);
                recordCommand.Parameters.AddWithValue(
                    "$applied_at_utc",
                    DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
                await recordCommand.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }

            transaction.Commit();
            applied.Add(migration.Id);
            newlyApplied.Add(migration.Id);
        }

        return newlyApplied.AsReadOnly();
    }

    private async Task EnsureMigrationTableAsync(
        SqliteConnection connection,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS schema_migrations (
                migration_id TEXT PRIMARY KEY NOT NULL,
                applied_at_utc TEXT NOT NULL
            );
            """;
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<HashSet<string>> ReadAppliedMigrationIdsAsync(
        SqliteConnection connection,
        CancellationToken cancellationToken)
    {
        var applied = new HashSet<string>(StringComparer.Ordinal);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT migration_id FROM schema_migrations;";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            applied.Add(reader.GetString(0));
        }

        return applied;
    }

    private IReadOnlyList<EmbeddedMigration> DiscoverMigrations()
    {
        var migrations = _assembly.GetManifestResourceNames()
            .Where(name =>
                name.Contains(ResourceMarker, StringComparison.Ordinal) &&
                name.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .Select(name =>
            {
                var markerIndex = name.LastIndexOf(ResourceMarker, StringComparison.Ordinal);
                var fileName = name[(markerIndex + ResourceMarker.Length)..];
                return new EmbeddedMigration(Path.GetFileNameWithoutExtension(fileName), name);
            })
            .OrderBy(migration => migration.Id, StringComparer.Ordinal)
            .ToArray();

        if (migrations.Length == 0)
        {
            throw new InvalidOperationException("No embedded SQLite migrations were found.");
        }

        if (migrations.Select(migration => migration.Id).Distinct(StringComparer.Ordinal).Count() != migrations.Length)
        {
            throw new InvalidOperationException("Embedded SQLite migration IDs must be unique.");
        }

        return migrations;
    }

    private string ReadMigrationSql(string resourceName)
    {
        using var stream = _assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Migration resource '{resourceName}' could not be opened.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private sealed record EmbeddedMigration(string Id, string ResourceName);
}
