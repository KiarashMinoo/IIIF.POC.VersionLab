using IIIF.Manifests.Serializer;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IIIF.POC.VersionLab.Services;

public sealed class IiifVersionLabService
{
    public VersionLabResult ConvertManifest(string json, IiifPresentationVersion targetVersion)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("Manifest JSON is required.", nameof(json));
        }

        var detectedVersion = IiifPresentationVersionDetector.Detect(json);

        // The SDK chooses the proper reader based on the detected input version.
        var manifest = IiifSerializer.DeserializeManifest(json);

        // The caller deliberately chooses the wire format to write.
        var outputJson = IiifSerializer.Serialize(
            manifest,
            new IiifSerializerOptions(targetVersion));

        var original = JObject.Parse(json);
        var output = JObject.Parse(outputJson);

        return new VersionLabResult
        {
            DetectedVersion = detectedVersion.ToString(),
            TargetVersion = targetVersion.ToString(),
            ManifestId = ReadId(output),
            ManifestType = ReadType(output),
            Label = ReadLabel(output["label"]),
            CanvasCount = CountCanvases(output),
            OriginalUsesLegacyShape = UsesLegacyShape(original),
            OutputUsesLegacyShape = UsesLegacyShape(output),
            HasServicePayloads = HasServicePayloads(output),
            OutputJson = output.ToString(Formatting.Indented),
            Warning = detectedVersion == IiifPresentationVersion.Unknown
                ? "The input version could not be detected. Check the @context and Manifest structure."
                : null
        };
    }

    private static string? ReadId(JObject obj)
    {
        return (string?)obj["id"] ?? (string?)obj["@id"];
    }

    private static string? ReadType(JObject obj)
    {
        return (string?)obj["type"] ?? (string?)obj["@type"];
    }

    private static bool UsesLegacyShape(JObject obj)
    {
        return obj["@id"] is not null
            || obj["@type"] is not null
            || obj["sequences"] is not null;
    }

    private static int CountCanvases(JObject obj)
    {
        if (obj["items"] is JArray v3Items)
        {
            return v3Items.Count(item =>
                string.Equals((string?)item["type"], "Canvas", StringComparison.OrdinalIgnoreCase));
        }

        if (obj["sequences"] is JArray sequences)
        {
            return sequences
                .OfType<JObject>()
                .Select(sequence => sequence["canvases"] as JArray)
                .Where(canvases => canvases is not null)
                .Sum(canvases => canvases!.Count);
        }

        return 0;
    }

    private static bool HasServicePayloads(JObject obj)
    {
        return obj
            .DescendantsAndSelf()
            .OfType<JProperty>()
            .Any(property =>
                string.Equals(property.Name, "service", StringComparison.OrdinalIgnoreCase)
                || string.Equals(property.Name, "services", StringComparison.OrdinalIgnoreCase));
    }

    private static string? ReadLabel(JToken? labelToken)
    {
        if (labelToken is null)
        {
            return null;
        }

        if (labelToken.Type == JTokenType.String)
        {
            return (string?)labelToken;
        }

        if (labelToken is JObject langMap)
        {
            foreach (var property in langMap.Properties())
            {
                if (property.Value is JArray array && array.First is not null)
                {
                    return (string?)array.First;
                }

                if (property.Value.Type == JTokenType.String)
                {
                    return (string?)property.Value;
                }
            }
        }

        if (labelToken is JArray arrayLabel && arrayLabel.First is not null)
        {
            return ReadLabel(arrayLabel.First);
        }

        return labelToken.ToString(Formatting.None);
    }
}
