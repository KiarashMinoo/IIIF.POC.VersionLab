# Samples

## Contents

- [Overview](#overview)
- [Files](#files)
- [Types & Members](#types--members)
- [Diagrams](#diagrams)
- [Examples](#examples)
- [See Also](#see-also)

## Overview

Samples provides the two example Manifests the UI offers as starting points: one written in the Presentation API 2.x shape and one written in the 3.0 shape, describing the same one-page book so the two representations are easy to compare.

## Files

| File | Primary type(s)/symbol(s) | LOC (approx) | Responsibility |
|---|---|---|---|
| `SampleManifests.cs` | `SampleManifests` | 124 | Holds the two embedded sample Manifest JSON strings |

## Types & Members

| Type | Kind | Summary | Inherits/Implements | Key Members |
|---|---|---|---|---|
| `SampleManifests` | static class | Exposes constant sample Manifest JSON | none | `LegacyV2Manifest`, `ModernV3Manifest` |

### SampleManifests

- **Kind**: static class
- **Namespace**: `IIIF.POC.VersionLab.Samples`
- **Inherits/Implements**: none
- **Key Properties**: both members are `const string` fields rather than properties
  - `LegacyV2Manifest : string` — a Presentation API 2.x Manifest (`sc:Manifest`) titled "Legacy IIIF 2.x Book", with one `sc:Sequence`, one `sc:Canvas`, and an embedded Image API 2 `service`
  - `ModernV3Manifest : string` — a Presentation API 3.0 Manifest titled "Modern IIIF 3.0 Book", with one `Canvas`/`AnnotationPage`/`Annotation` chain and an embedded `ImageService3` `service`
- **Key Methods**: none
- **Events**: none
- **Constructors/Factories**: none — static class, all members are compile-time constants
- **Thread-safety / immutability**: immutable; both fields are `const`
- **Serialization notes**: the values are raw JSON text; nothing in this class parses or deserializes them
- **Validation notes**: *Not applicable*
- **Usage Recipe**: `IndexModel.OnGet` reads `SampleManifests.LegacyV2Manifest` or `SampleManifests.ModernV3Manifest` based on the `sample` query parameter to seed `InputJson`.

## Diagrams

*Not applicable* — `SampleManifests` is a single static data holder with no collaborating types.

## Examples

`LegacyV2Manifest` describes a one-page book using the `sc:Manifest` / `sc:Sequence` / `sc:Canvas` shape with a `dctypes:Image` resource. `ModernV3Manifest` describes the same book using the Presentation 3.0 `items` / `Canvas` / `AnnotationPage` / `Annotation` shape.

## See Also

- [Pages](../Pages/README.md) — consumes both constants from `IndexModel.OnGet`
- [Docs home](../README.md)

[↑ Back to top](#contents)
