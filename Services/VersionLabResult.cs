namespace IIIF.POC.VersionLab.Services;

public sealed class VersionLabResult
{
    public string DetectedVersion { get; init; } = "";
    public string TargetVersion { get; init; } = "";
    public string? ManifestId { get; init; }
    public string? ManifestType { get; init; }
    public string? Label { get; init; }
    public int CanvasCount { get; init; }
    public bool OriginalUsesLegacyShape { get; init; }
    public bool OutputUsesLegacyShape { get; init; }
    public bool HasServicePayloads { get; init; }
    public string OutputJson { get; init; } = "";
    public string? Warning { get; init; }
}
