# Milestone 1 — Core foundation

## Goal

Create the smallest reliable foundation on which later gameplay systems can be built. This milestone is infrastructure, not a playable vertical slice.

## Included

1. **C# core project**
   - LowTide.Core targets .NET 10.
   - It has no Godot package or assembly references.
2. **Kernel lifecycle**
   - Registered modules initialize in ascending LoadOrder.
   - Shutdown runs in reverse initialization order.
   - Failed initialization triggers best-effort rollback and event-subscription cleanup.
3. **Event bus**
   - Exact event-type subscriptions.
   - Descending numeric priority, stable registration order for ties.
   - Cancellable events stop dispatch immediately.
   - Subscription leases and module-owner cleanup.
4. **Deterministic random**
   - PCG32 implementation with explicit seed and stream.
   - Bounded integer generation avoids modulo bias.
5. **SQLite foundation**
   - One database per save slot.
   - Foreign-key enforcement and WAL configuration.
   - Versioned embedded SQL migrations.
   - Initial tables for save metadata, world state, active characters, player bonds, NPC-to-NPC bonds, facts, chats, stories, pending events, completed events, and Ink snapshots.
   - Database triggers reject new roster-scoped records for inactive characters.
6. **JSON contracts**
   - JSON Schema 2020-12 starter contracts for character, schedule, messages, stories, and world packs.
   - Exact field-level gameplay semantics can be expanded in later, separately validated work.
7. **CI and contributor guardrails**
   - Public GitHub-hosted Ubuntu runner.
   - Restore, build, xUnit tests, and JSON syntax/duplicate-key checks.
   - Agent and contributor instructions.

## Explicitly excluded

- Godot project files, scenes, navigation, sprites, portraits, audio, and UI.
- Full gameplay implementation for relationships, schedules, gossip, jobs, messages, or endings.
- Complete runtime JSON Schema validation and the community mod loader.
- Atomic backup UX, save-slot menu integration, cloud saves, and migration rollback tooling.
- CONTENT-LICENSE.md or any modification to LICENSE.

## Acceptance evidence

The milestone is only complete when the public CI run for this branch reports successful restore/build/tests/JSON checks and the resulting diff has been reviewed. A pushed commit alone is not validation.

## Follow-on work

After this foundation is validated, the next implementation should add the first minimal simulation module and a small headless scenario. Godot integration and visual production should remain separate from the core until the core contracts are stable.
