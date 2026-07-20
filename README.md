# IIIF.VersionLab

A lightweight ASP.NET Core Razor Pages sample for demonstrating version-aware IIIF serialization with `IIIF.Manifest.Serializer.Net`.

This app installs the SDK from NuGet:

```xml
<PackageReference Include="IIIF.Manifest.Serializer.Net" Version="3.0.10" />
```

## What it demonstrates

- Detecting a Manifest's IIIF Presentation version.
- Reading Presentation API 2.x or 3.0 JSON.
- Normalizing through the SDK.
- Serializing to a deliberately selected output version:
  - Presentation API 3.0
  - Presentation API 2.1
  - Presentation API 2.0
- Showing original and converted JSON side by side.

## Run

```bash
dotnet restore
dotnet run
```

Then open the local URL printed by ASP.NET Core.

## Update package version

If you publish a newer package version:

```bash
dotnet add package IIIF.Manifest.Serializer.Net --version <your-version>
```

## Main code path

```csharp
var detected = IiifPresentationVersionDetector.Detect(json);

var manifest = IiifSerializer.DeserializeManifest(json);

var outputJson = IiifSerializer.Serialize(
    manifest,
    new IiifSerializerOptions(IiifPresentationVersion.V3_0));
```
