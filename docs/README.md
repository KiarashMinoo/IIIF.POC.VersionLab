# IIIF Version Lab — Documentation

## Contents

- [Overview](#overview)
- [Entry point](#entry-point)
- [Areas](#areas)
- [Diagrams](#diagrams)

## Overview

IIIF Version Lab is an ASP.NET Core Razor Pages application built to exercise `IIIF.Manifest.Serializer.Net`. A user pastes a IIIF Presentation Manifest (2.x or 3.0), the app detects its version, deserializes it through the SDK, and re-serializes it to a chosen target version (3.0, 2.1, or 2.0), showing a summary of both the input and the output side by side.

## Entry point

| File | Primary type(s)/symbol(s) | LOC (approx) | Responsibility |
|---|---|---|---|
| `Program.cs` | top-level statements | 19 | Configures Razor Pages, registers `IiifVersionLabService` as a singleton, and starts the ASP.NET Core pipeline |
| `IIIF.POC.VersionLab.csproj` | project manifest | 13 | Targets `net8.0` with nullable/implicit usings enabled and references `IIIF.Manifest.Serializer.Net` |

## Areas

- [Pages](./Pages/README.md) — the Razor Page and page model that serve the UI
- [Samples](./Samples/README.md) — embedded example Manifest JSON used to seed the form
- [Services](./Services/README.md) — the conversion service and its result type

## Diagrams

### Request flow

```mermaid
sequenceDiagram
    participant B as Browser
    participant M as IndexModel
    participant S as IiifVersionLabService
    participant SDK as IIIF.Manifest.Serializer.Net
    B->>M: GET /?sample=v2|v3
    M-->>B: Form pre-filled from SampleManifests
    B->>M: POST / (InputJson, TargetVersion)
    M->>S: ConvertManifest(json, targetVersion)
    S->>SDK: Detect / DeserializeManifest / Serialize
    SDK-->>S: output JSON
    S-->>M: VersionLabResult
    M-->>B: Rendered summary and converted JSON
```

This is the full round trip from the form to the SDK and back, covering both the [Pages](./Pages/README.md) and [Services](./Services/README.md) areas.

[↑ Back to top](#contents)
