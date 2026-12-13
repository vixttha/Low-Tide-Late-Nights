# Low Tide, Late Nights

A narrative social simulation about a summer on Harbor Street: shared living, work, friendships, relationships, secrets, gossip, and the choices that shape the season.

## Current direction

- **World view:** top-down 2D exploration using a 48×48 base pixel-art tile scale.
- **Character presentation:** detailed modern-anime-style portraits for conversations and smartphone interactions.
- **Season structure:** a configurable summer calendar, with a 90-day default and a smaller three-character, seven-day vertical-slice preset.
- **Visual boundary:** characters are adults (18+); visual assets remain strictly safe-for-work.
- **Engine boundary:** gameplay rules and persistence begin in an engine-independent C# core. Godot-facing adapters belong in a separate host layer.

The exact character sprite bounding boxes, animation frame counts and speeds, portrait canvas dimensions, and viewport scaling remain open production specifications.

## Repository status

This repository is at the **Milestone 1 foundation** stage. The current branch establishes the first reusable systems and CI checks; it is not yet a playable game.

Implemented in this foundation:
- C# system-module lifecycle and ordered kernel startup/shutdown.
- A synchronous priority-ordered event bus with cancellable events and owner-scoped cleanup.
- A deterministic PCG32 random service.
- A versioned, per-save-slot SQLite schema and migration runner.
- Initial JSON Schema 2020-12 contracts for character, schedule, messaging, story, and world data.
- GitHub Actions build, test, and JSON syntax validation.

Not yet implemented:
- A Godot project, scenes, maps, sprites, portraits, or UI.
- The complete content validator and mod loader.
- The full relationship, gossip, smartphone, schedule, and economy gameplay systems.
- A playable vertical slice or production save-slot UX.

## Development requirements

- .NET 10 SDK (LTS).
- Python 3.10 or later for repository JSON checks.
- A .NET-enabled Godot build will be needed when the Godot host is introduced.

Run these commands from the repository root:

    dotnet restore LowTide.sln
    dotnet build LowTide.sln --configuration Release
    dotnet test LowTide.sln --configuration Release
    python tools/validate_json.py

## Project layout

- src/LowTide.Core/ — engine-independent game systems.
- tests/LowTide.Core.Tests/ — headless xUnit tests.
- schemas/ — versioned JSON data contracts.
- src/LowTide.Core/Persistence/Sqlite/Migrations/ — ordered SQL migrations.
- docs/ — milestone, architecture, technical-baseline, and licensing status.
- tools/ — repository validation scripts.

See docs/MILESTONE-1-FOUNDATION.md, docs/TECHNICAL-BASELINE.md, and CONTRIBUTING.md before making changes.
