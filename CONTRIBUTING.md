# Contributing

Thanks for helping build Low Tide, Late Nights.

## Development setup

Install the .NET 10 SDK and Python 3.10 or later. Then run:

    dotnet restore LowTide.sln
    dotnet build LowTide.sln --configuration Release
    dotnet test LowTide.sln --configuration Release
    python tools/validate_json.py

The LowTide.Core project is engine-independent. Do not add Godot references to it. A future Godot host should reference the core and translate engine input, scene lifecycle, and presentation into core-facing operations.

## Pull requests

- Keep changes focused on one milestone or issue.
- Include or update tests for changed behavior.
- Keep SQL migrations additive and ordered. Do not rewrite a migration that may already have been applied to a save.
- Preserve deterministic behavior by using IRandomService.
- Do not add executable community-mod payloads. The intended community-content boundary is declarative data and approved asset formats.
- Include provenance and license details for third-party fonts, images, audio, and other assets before proposing them for inclusion.

## Content expectations

- Every represented character must be unambiguously an adult (18+).
- Narrative content may address mature adult themes, but visual assets must remain strictly safe-for-work.
- Do not submit explicit sexual imagery or content that conflicts with the project's SFW visual standard.
- Keep exact sprite-frame sizes, portrait resolutions, and animation timing open until art prototyping establishes them.

## Licensing status

The default-branch LICENSE currently contains the repository's MIT license and is preserved as-is. The proposed separation of MIT code from CC-BY-SA-4.0 official writing and art is not implemented by this milestone because its owner-approval evidence has not yet been independently verified. See docs/LICENSING-STATUS.md. Do not add a new license file or make assumptions about the proposed content-license scope.
