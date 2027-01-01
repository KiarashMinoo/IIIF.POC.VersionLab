# IIIF.POC.VersionLab

A proof-of-concept ASP.NET Core Razor Pages app for `IIIF.Manifest.Serializer.Net`. Paste a IIIF Presentation Manifest, detect its version, and serialize it to a chosen target version, with the original and converted JSON shown side by side.

This is a proof-of-concept repository, open source under the [MIT License](LICENSE).

[![Architecture diagram](https://gitdiagram.com/diagram-badge.svg)](https://gitdiagram.com/kiarashminoo/IIIF.POC.VersionLab?utm_source=readme&utm_medium=badge)

## What it demonstrates

- Detecting a Manifest's IIIF Presentation version.
- Reading Presentation API 2.x or 3.0 JSON.
- Normalizing through the SDK.
- Serializing to a deliberately selected output version:
  - Presentation API 3.0
  - Presentation API 2.1
  - Presentation API 2.0
- Showing original and converted JSON side by side.

## Package source

The project restores from the default NuGet feed (`https://api.nuget.org/v3/index.json`); no custom feed is configured.

```xml
<PackageReference Include="IIIF.Manifest.Serializer.Net" Version="3.0.17" />
```

## Build

```bash
dotnet restore
dotnet build -c Release
```

## Run

```bash
dotnet run
```

Then open the local URL printed by ASP.NET Core.

## Update package version

If you publish a newer package version:

```bash
dotnet add package IIIF.Manifest.Serializer.Net --version <your-version>
```

## Documentation

This repository publishes generated documentation under [`docs/`](docs/README.md).

- Pages `Types:1` `Files:4` `Diagrams:✓`
- Samples `Types:1` `Files:1` `Diagrams:✗`
- Services `Types:2` `Files:2` `Diagrams:✓`

**Last generated:** 2026-08-12

## Author

Built by [Ahmad Kiarash Minoo](https://kiarashminoo.com/). Read the [IIIF.Manifest.Serializer.Net overview](https://kiarashminoo.com/projects/iiif-manifest-serializer-net/).

## License

This repository is open source under the [MIT License](LICENSE).
