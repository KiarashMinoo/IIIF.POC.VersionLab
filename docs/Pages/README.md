# Pages

## Contents

- [Overview](#overview)
- [Files](#files)
- [Types & Members](#types--members)
- [Validation & Constraints](#validation--constraints)
- [Package Dependencies](#package-dependencies)
- [Diagrams](#diagrams)
- [Examples](#examples)
- [See Also](#see-also)

## Overview

Pages holds the single Razor Page that makes up the application's UI. `Index.cshtml` renders a form for pasting a Manifest and choosing a target Presentation version, and `IndexModel` binds that form, calls the conversion service, and exposes the result or an error message back to the view.

## Files

| File | Primary type(s)/symbol(s) | LOC (approx) | Responsibility |
|---|---|---|---|
| `Index.cshtml` | Razor markup | 100 | Renders the toolbar, input/output panels, and result summary |
| `Index.cshtml.cs` | `IndexModel` | 47 | Handles `GET`/`POST` for the conversion form |
| `_ViewImports.cshtml` | view imports | 2 | Declares the page namespace and registers ASP.NET Core tag helpers |
| `_ViewStart.cshtml` | view start | 3 | Disables the shared layout for this page |

## Types & Members

| Type | Kind | Summary | Inherits/Implements | Key Members |
|---|---|---|---|---|
| `IndexModel` | sealed class | Page model backing `Index.cshtml`; binds manifest input, runs the conversion, and exposes the result | `PageModel` | `InputJson`, `TargetVersion`, `Result`, `ErrorMessage`, `OnGet(string?)`, `OnPost()` |

### IndexModel

- **Kind**: sealed class
- **Namespace**: `IIIF.POC.VersionLab.Pages`
- **Inherits/Implements**: `PageModel`
- **Attributes**: `[BindProperty]` on `InputJson` and `TargetVersion`
- **Key Properties**:
  - `InputJson : string` — bound textarea content, defaults to `SampleManifests.LegacyV2Manifest`
  - `TargetVersion : string` — bound select value naming the target `IiifPresentationVersion`, defaults to `V3_0`
  - `Result : VersionLabResult?` — populated after a successful `POST`
  - `ErrorMessage : string?` — set when the conversion throws
- **Key Methods**:
  - `OnGet(string? sample)` — loads `SampleManifests.ModernV3Manifest` when `sample` is `"v3"` (case-insensitive), otherwise `SampleManifests.LegacyV2Manifest`
  - `OnPost()` — parses `TargetVersion` with `Enum.Parse<IiifPresentationVersion>`, calls `IiifVersionLabService.ConvertManifest`, and stores the result or the caught exception's message
- **Events**: none
- **Constructors/Factories**: `IndexModel(IiifVersionLabService service)` — receives the singleton service through dependency injection
- **Thread-safety / immutability**: not thread-safe; Razor Pages creates a new instance per request
- **Serialization notes**: *Not applicable*
- **Validation notes**: an invalid `TargetVersion` fails `Enum.Parse` and is surfaced through `ErrorMessage` rather than a model validation error
- **Usage Recipe**:

  ```
  GET  /?sample=v3        -> pre-fills InputJson with the modern sample
  POST /                  -> InputJson + TargetVersion=V2_1 runs the conversion
  ```

## Validation & Constraints

`TargetVersion` must match one of the `IiifPresentationVersion` enum member names (`V3_0`, `V2_1`, `V2_0`); any other value raises an exception in `OnPost` that is caught and shown as `ErrorMessage`.

## Package Dependencies

| Package | Version | Description | Links |
|---|---|---|---|
| IIIF.Manifest.Serializer.Net | 3.0.17 | Version-aware IIIF Presentation API manifest serializer using Newtonsoft.Json | [NuGet](https://www.nuget.org/packages/IIIF.Manifest.Serializer.Net/3.0.17) · [Repository](https://github.com/KiarashMinoo/IIIF.Manifest.Serializer.Net) |

`Index.cshtml` and `IndexModel` reference the `IIIF.Manifests.Serializer` namespace for the `IiifPresentationVersion` enum used to populate and bind the target-version select. The conversion call itself lives in [Services](../Services/README.md#iiifversionlabservice).

## Diagrams

### Form submission

```mermaid
sequenceDiagram
    participant B as Browser
    participant M as IndexModel
    participant S as IiifVersionLabService
    B->>M: OnGet(sample)
    M-->>B: InputJson from SampleManifests
    B->>M: OnPost()
    M->>S: ConvertManifest(InputJson, TargetVersion)
    S-->>M: VersionLabResult or exception
    M-->>B: Result / ErrorMessage
```

This mirrors the request flow in the [docs landing page](../README.md#request-flow), scoped to what `IndexModel` itself does.

## Examples

Visiting `/?sample=v2` pre-fills the form with the legacy 2.x sample. Submitting the form with `TargetVersion=V3_0` posts to `/`, runs the conversion, and renders the detected version, target version, canvas count, and converted JSON in the result panels.

## See Also

- [Services](../Services/README.md) — `IiifVersionLabService` and `VersionLabResult` consumed by `IndexModel`
- [Samples](../Samples/README.md) — sample Manifests loaded by `OnGet`
- [Docs home](../README.md)

[↑ Back to top](#contents)
