# Technical baseline

## Runtime

- Target framework: net10.0.
- SDK selection: .NET 10 SDK, allowing later feature bands within the 10.0 line.
- Tests: xUnit v3.
- Persistence provider: Microsoft.Data.Sqlite 10.0.x.

### Why .NET 10

The Provenistem catalog's initial FEAT-000001 acceptance criteria refer to .NET 8. Microsoft lists .NET 8 support as ending on **November 10, 2026**. Godot 4.8 stable was released on **December 10, 2026**, and its C# documentation requires .NET 10 or later. The foundation therefore targets .NET 10 LTS rather than introducing a new codebase on an unsupported runtime.

This is a technical compatibility correction for the implementation branch. The Provenistem catalog has not been modified in this pass. Reconcile its .NET target wording when the catalog is next explicitly authorized for update.

Sources:
- [Microsoft .NET lifecycle](https://learn.microsoft.com/lifecycle/products/microsoft-net-and-net-core)
- [Godot 4.8 release archive](https://godotengine.org/download/archive/)
- [Godot C# prerequisites](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_basics.html)

## Engine boundary

The core library is not pinned to a Godot project version and must not reference Godot assemblies. Godot 4.8 is the current stable C# baseline considered during this foundation; the eventual host project should pin its exact engine release and export templates when that project is created.

## Determinism

Pcg32RandomService is an explicit, versioned algorithm choice. Do not silently replace it with System.Random. If the algorithm ever changes, consider save compatibility and deterministic replay requirements.

## Persistence

- Each save slot owns its own SQLite database.
- Foreign keys are enabled on every opened connection.
- WAL mode is requested for file-backed slot databases.
- Migration files are append-only and embedded into the core assembly.
- The runner tracks applied migration IDs in schema_migrations.
- The initial migration adds constraints and triggers to keep newly written character-scoped data within the active roster.

slots_index.json, global profile metadata, atomic SQLite backup checkpoints, and mod-drift handling are later save-system work; they are not claimed as implemented here.
