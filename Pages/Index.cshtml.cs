using IIIF.Manifests.Serializer;
using IIIF.POC.VersionLab.Samples;
using IIIF.POC.VersionLab.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IIIF.POC.VersionLab.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IiifVersionLabService _service;

    public IndexModel(IiifVersionLabService service)
    {
        _service = service;
    }

    [BindProperty]
    public string InputJson { get; set; } = SampleManifests.LegacyV2Manifest;

    [BindProperty]
    public string TargetVersion { get; set; } = nameof(IiifPresentationVersion.V3_0);

    public VersionLabResult? Result { get; private set; }

    public string? ErrorMessage { get; private set; }

    public void OnGet(string? sample = null)
    {
        InputJson = string.Equals(sample, "v3", StringComparison.OrdinalIgnoreCase)
            ? SampleManifests.ModernV3Manifest
            : SampleManifests.LegacyV2Manifest;
    }

    public void OnPost()
    {
        try
        {
            var version = Enum.Parse<IiifPresentationVersion>(TargetVersion);
            Result = _service.ConvertManifest(InputJson, version);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}
