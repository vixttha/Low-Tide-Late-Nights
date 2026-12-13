# Agent and contributor guardrails

## Execution and authority

- Work in one explicitly selected branch and one continuous implementation lane. Do not delegate work to parallel agents.
- Do not push implementation changes directly to main.
- Do not merge a pull request or change the default branch without explicit owner approval.
- Preserve the dedicated Provenistem branch as the catalog/package record. It is not the application implementation base.
- Treat catalog records as project requirements and recorded decision history. A catalog field claiming owner approval is not, by itself, primary evidence of an approval message when that approval has been specifically flagged as unverified.
- Do not change license files, add a content license, or describe the dual-license proposal as verified until the owner approval is independently confirmed.
- Do not add personal identity details to public project artifacts.

## Architecture

- LowTide.Core must remain independent of Godot assemblies and engine APIs.
- Godot integration belongs in a separate host/adapter project and communicates through explicit interfaces, commands, and events.
- System modules initialize in ascending LoadOrder and shut down in reverse order.
- Event subscriptions created by a module must be registered with that module as owner so shutdown can detach them.
- Events are synchronous and deterministic in this foundation. Higher-priority handlers execute first; equal-priority handlers retain registration order.
- Use the seeded IRandomService for simulation randomness. Do not introduce unseeded System.Random into gameplay logic.
- Persist one SQLite database per save slot. Enable foreign keys and WAL mode, and use ordered, immutable migration files.
- Active-roster reads and writes must not leak state for characters outside the save's active roster.

## Validation

Before reporting completion:

1. Build the complete solution in Release mode.
2. Run all xUnit tests.
3. Run python tools/validate_json.py.
4. Inspect the Git diff and confirm no unrelated files or license files changed.
5. Report any checks that could not be run; never claim a check passed without its result.

## Scope discipline

- Do not claim that a foundation, schema, or test harness constitutes a playable game.
- Keep unresolved production specifications open rather than inventing sprite dimensions, art resolutions, animation rates, or gameplay values.
- Do not expand catalog scope merely to make a milestone appear complete.
