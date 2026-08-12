# Services

## Contents

- [Overview](#overview)
- [Files](#files)
- [Types & Members](#types--members)
- [Serialization & Contracts](#serialization--contracts)
- [Validation & Constraints](#validation--constraints)
- [Package Dependencies](#package-dependencies)
- [Diagrams](#diagrams)
- [Examples](#examples)
- [See Also](#see-also)

## Overview

Services contains the conversion logic behind the UI. `IiifVersionLabService` wraps the three SDK calls — detect, deserialize, serialize — and builds a `VersionLabResult` that summarizes both the original and the converted Manifest for display.

## Files

| File | Primary type(s)/symbol(s) | LOC (approx) | Responsibility |
|---|---|---|---|
| `IiifVersionLabService.cs` | `IiifVersionLabService` | 129 | Converts an input Manifest JSON string to a chosen target Presentation version and summarizes both sides |
| `VersionLabResult.cs` | `VersionLabResult` | 16 | Data-transfer type describing the outcome of one conversion |

## Types & Members

| Type | Kind | Summary | Inherits/Implements | Key Members |
|---|---|---|---|---|
| `IiifVersionLabService` | sealed class | Detects the input version, deserializes it, serializes it to the requested target version, and computes summary metrics | none | `ConvertManifest(string, IiifPresentationVersion)` |
| `VersionLabResult` | sealed class | Holds the versions, identifiers, counts, converted JSON, and any warning from a conversion | none | `DetectedVersion`, `TargetVersion`, `ManifestId`, `ManifestType`, `Label`, `CanvasCount`, `OriginalUsesLegacyShape`, `OutputUsesLegacyShape`, `HasServicePayloads`, `OutputJson`, `Warning` |

### IiifVersionLabService

- **Kind**: sealed class
- **Namespace**: `IIIF.POC.VersionLab.Services`
- **Inherits/Implements**: none
- **Attributes**: none
- **Key Methods**:
  - `ConvertManifest(string json, IiifPresentationVersion targetVersion) : VersionLabResult` — throws `ArgumentException` when `json` is null or whitespace; otherwise detects the version with `IiifPresentationVersionDetector.Detect`, deserializes with `IiifSerializer.DeserializeManifest`, serializes to `targetVersion` with `IiifSerializer.Serialize`, and builds the result from both the original and output JSON
  - Private helpers `ReadId`, `ReadType`, `ReadLabel`, `UsesLegacyShape`, `CountCanvases`, `HasServicePayloads` read the parsed `JObject`s to fill the summary fields; `ReadLabel` recurses through string, language-map, and array label shapes, and `CountCanvases` reads either the 3.0 `items` array or the 2.x `sequences`/`canvases` arrays
- **Constructors/Factories**: default constructor; registered as a singleton in `Program.cs`
- **Thread-safety / immutability**: holds no mutable instance state, so concurrent calls to `ConvertManifest` are safe under its singleton registration
- **Serialization notes**: parses both the original and converted JSON independently with `Newtonsoft.Json.Linq.JObject`, separate from the SDK's own (de)serialization, purely to extract summary fields
- **Validation notes**: raises `ArgumentException("Manifest JSON is required.", nameof(json))` for null/empty/whitespace input; sets `Warning` when `IiifPresentationVersionDetector.Detect` returns `IiifPresentationVersion.Unknown`
- **Usage Recipe**:

  ```csharp
  var service = new IiifVersionLabService();
  var result = service.ConvertManifest(inputJson, IiifPresentationVersion.V3_0);
  ```

### VersionLabResult

- **Kind**: sealed class (DTO)
- **Namespace**: `IIIF.POC.VersionLab.Services`
- **Inherits/Implements**: none
- **Key Properties**: `DetectedVersion : string`, `TargetVersion : string`, `ManifestId : string?`, `ManifestType : string?`, `Label : string?`, `CanvasCount : int`, `OriginalUsesLegacyShape : bool`, `OutputUsesLegacyShape : bool`, `HasServicePayloads : bool`, `OutputJson : string`, `Warning : string?` — all `init`-only
- **Key Methods**: none
- **Constructors/Factories**: object initializer only; every instance is built inside `IiifVersionLabService.ConvertManifest`
- **Thread-safety / immutability**: immutable after construction
- **Serialization notes**: `OutputJson` holds the indented JSON produced by `IiifSerializer.Serialize`; the type itself is not serialized elsewhere in this project
- **Usage Recipe**: consumed by `IndexModel.Result` in [Pages](../Pages/README.md#indexmodel) to render the summary and converted JSON panels.

## Serialization & Contracts

`VersionLabResult.OutputJson` is the indented (`Formatting.Indented`) JSON string returned by `IiifSerializer.Serialize`. `IiifVersionLabService` re-parses both the original and that output with `JObject.Parse` to compute the summary fields; it does not alter the SDK's output before exposing it.

## Validation & Constraints

`ConvertManifest` requires a non-null, non-whitespace `json` argument. It does not validate `targetVersion` beyond what `IiifSerializerOptions` accepts.

## Package Dependencies

| Package | Version | Description | Links |
|---|---|---|---|
| IIIF.Manifest.Serializer.Net | 3.0.17 | Version-aware IIIF Presentation API manifest serializer using Newtonsoft.Json | [NuGet](https://www.nuget.org/packages/IIIF.Manifest.Serializer.Net/3.0.17) · [Repository](https://github.com/KiarashMinoo/IIIF.Manifest.Serializer.Net) |

## Diagrams

### Type relationships

```mermaid
classDiagram
    class IiifVersionLabService {
      +ConvertManifest(json, targetVersion) VersionLabResult
    }
    class VersionLabResult {
      +DetectedVersion string
      +TargetVersion string
      +CanvasCount int
      +OutputJson string
    }
    class IiifSerializer
    class IiifPresentationVersionDetector
    IiifVersionLabService --> VersionLabResult : builds
    IiifVersionLabService --> IiifSerializer : uses
    IiifVersionLabService --> IiifPresentationVersionDetector : uses
```

`IiifSerializer` and `IiifPresentationVersionDetector` come from the `IIIF.Manifest.Serializer.Net` package listed above.

## Examples

```csharp
var result = new IiifVersionLabService()
    .ConvertManifest(SampleManifests.LegacyV2Manifest, IiifPresentationVersion.V3_0);

// result.DetectedVersion == "V2_0"
// result.CanvasCount == 1
```

## See Also

- [Pages](../Pages/README.md) — `IndexModel` is the sole consumer of this service
- [Docs home](../README.md)

[↑ Back to top](#contents)
