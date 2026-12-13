using LowTide.Core.Persistence.Sqlite;
using Microsoft.Data.Sqlite;
using Xunit;

namespace LowTide.Core.Tests.Persistence;

public sealed class SqliteMigrationRunnerTests
{
    [Fact]
    public async Task AppliesInitialMigrationAndIsIdempotent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var directory = CreateTemporaryDirectory();
        var databasePath = Path.Combine(directory, "slot-a.db");

        try
        {
            await using var connection = await SqliteDatabase.OpenAsync(databasePath, cancellationToken);
            var runner = new SqliteMigrationRunner();

            var firstRun = await runner.ApplyAsync(connection, cancellationToken);
            var secondRun = await runner.ApplyAsync(connection, cancellationToken);

            Assert.Contains("0001_initial_schema", firstRun);
            Assert.Empty(secondRun);

            var tables = await ReadTableNamesAsync(connection, cancellationToken);
            Assert.Contains("save_meta", tables);
            Assert.Contains("world_state", tables);
            Assert.Contains("character_state", tables);
            Assert.Contains("npc_bonds", tables);
            Assert.Contains("npc_social_bonds", tables);
            Assert.Contains("known_facts", tables);
            Assert.Contains("chat_channels", tables);
            Assert.Contains("chat_messages", tables);
            Assert.Contains("story_posts", tables);
            Assert.Contains("pending_message_events", tables);
            Assert.Contains("completed_events", tables);
            Assert.Contains("ink_snapshots", tables);

            Assert.Equal(1L, await ReadInt64Async(connection, "PRAGMA foreign_keys;", cancellationToken));
            Assert.Equal("wal", await ReadStringAsync(connection, "PRAGMA journal_mode;", cancellationToken));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task RejectsNewKnownFactsForCharactersOutsideActiveRoster()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var directory = CreateTemporaryDirectory();
        var databasePath = Path.Combine(directory, "slot-b.db");

        try
        {
            await using var connection = await SqliteDatabase.OpenAsync(databasePath, cancellationToken);
            var runner = new SqliteMigrationRunner();
            _ = await runner.ApplyAsync(connection, cancellationToken);

            await ExecuteAsync(
                connection,
                """
                INSERT INTO character_state (character_id, display_name, age, in_active_roster)
                VALUES ('inactive_character', 'Inactive Character', 24, 0);
                """,
                cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO known_facts (
                    fact_id,
                    character_id,
                    fact_key,
                    value_json,
                    learned_day,
                    learned_slot,
                    source_type,
                    shareability
                )
                VALUES (
                    'inactive_fact',
                    'inactive_character',
                    'rumor',
                    '{}',
                    1,
                    'morning',
                    'system',
                    'mundane'
                );
                """;

            var exception = await Assert.ThrowsAsync<SqliteException>(
                () => command.ExecuteNonQueryAsync(cancellationToken));

            Assert.Contains("active-roster", exception.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), $"lowtide-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    private static async Task ExecuteAsync(SqliteConnection connection, string sql, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task<List<string>> ReadTableNamesAsync(SqliteConnection connection, CancellationToken cancellationToken)
    {
        var names = new List<string>();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT name
            FROM sqlite_master
            WHERE type = 'table'
              AND name NOT LIKE 'sqlite_%'
            ORDER BY name;
            """;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private static async Task<long> ReadInt64Async(SqliteConnection connection, string sql, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        var value = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static async Task<string> ReadStringAsync(SqliteConnection connection, string sql, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        var value = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
    }
}
