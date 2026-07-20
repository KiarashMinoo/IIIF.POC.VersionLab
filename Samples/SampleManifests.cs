namespace IIIF.POC.VersionLab.Samples;

public static class SampleManifests
{
    public const string LegacyV2Manifest = """
{
  "@context": "http://iiif.io/api/presentation/2/context.json",
  "@id": "https://example.org/iiif/legacy-book/manifest",
  "@type": "sc:Manifest",
  "label": "Legacy IIIF 2.x Book",
  "description": "A small Presentation API 2.x sample manifest.",
  "license": "https://creativecommons.org/licenses/by/4.0/",
  "attribution": "Provided by Example Institution",
  "sequences": [
    {
      "@id": "https://example.org/iiif/legacy-book/sequence/normal",
      "@type": "sc:Sequence",
      "canvases": [
        {
          "@id": "https://example.org/iiif/legacy-book/canvas/p1",
          "@type": "sc:Canvas",
          "label": "Page 1",
          "height": 1800,
          "width": 1200,
          "images": [
            {
              "@id": "https://example.org/iiif/legacy-book/annotation/p1-image",
              "@type": "oa:Annotation",
              "motivation": "sc:painting",
              "resource": {
                "@id": "https://example.org/iiif/legacy-book/page1/full/max/0/default.jpg",
                "@type": "dctypes:Image",
                "format": "image/jpeg",
                "height": 1800,
                "width": 1200,
                "service": {
                  "@context": "http://iiif.io/api/image/2/context.json",
                  "@id": "https://example.org/iiif/legacy-book/page1",
                  "profile": "http://iiif.io/api/image/2/level1.json"
                }
              },
              "on": "https://example.org/iiif/legacy-book/canvas/p1"
            }
          ]
        }
      ]
    }
  ]
}
""";

    public const string ModernV3Manifest = """
{
  "@context": "http://iiif.io/api/presentation/3/context.json",
  "id": "https://example.org/iiif/modern-book/manifest",
  "type": "Manifest",
  "label": {
    "en": [
      "Modern IIIF 3.0 Book"
    ]
  },
  "summary": {
    "en": [
      "A small Presentation API 3.0 sample manifest."
    ]
  },
  "rights": "https://creativecommons.org/licenses/by/4.0/",
  "requiredStatement": {
    "label": {
      "en": [
        "Attribution"
      ]
    },
    "value": {
      "en": [
        "Provided by Example Institution"
      ]
    }
  },
  "items": [
    {
      "id": "https://example.org/iiif/modern-book/canvas/p1",
      "type": "Canvas",
      "label": {
        "en": [
          "Page 1"
        ]
      },
      "height": 1800,
      "width": 1200,
      "items": [
        {
          "id": "https://example.org/iiif/modern-book/page/p1/1",
          "type": "AnnotationPage",
          "items": [
            {
              "id": "https://example.org/iiif/modern-book/annotation/p1-image",
              "type": "Annotation",
              "motivation": "painting",
              "target": "https://example.org/iiif/modern-book/canvas/p1",
              "body": {
                "id": "https://example.org/iiif/modern-book/page1/full/max/0/default.jpg",
                "type": "Image",
                "format": "image/jpeg",
                "height": 1800,
                "width": 1200,
                "service": [
                  {
                    "@context": "http://iiif.io/api/image/3/context.json",
                    "id": "https://example.org/iiif/modern-book/page1",
                    "type": "ImageService3",
                    "profile": "level1"
                  }
                ]
              }
            }
          ]
        }
      ]
    }
  ]
}
""";
}
