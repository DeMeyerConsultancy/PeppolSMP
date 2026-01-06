using System.Xml.Linq;
using PeppolSMP.Lookup.Identifiers;

namespace PeppolSMP.Lookup.Models;

/// <summary>
/// Represents a Service Group response from an SMP.
/// Port of ServiceGroupType from peppol-commons.
/// </summary>
public class ServiceGroupResponse
{
    /// <summary>
    /// The participant identifier
    /// </summary>
    public IParticipantIdentifier ParticipantIdentifier { get; set; } = null!;

    /// <summary>
    /// References to service metadata
    /// </summary>
    public List<ServiceMetadataReference> ServiceMetadataReferences { get; set; } = new();

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }

    /// <summary>
    /// The raw XML response (if available)
    /// </summary>
    public string? RawXml { get; set; }

    /// <summary>
    /// Parses a Service Group from XML
    /// </summary>
    public static ServiceGroupResponse? ParseXml(string xml)
    {
        try
        {
            var doc = XDocument.Parse(xml);
            var root = doc.Root;
            if (root == null) return null;

            // Handle different namespaces (Peppol SMP and BDXR)
            var ns = root.GetDefaultNamespace();

            var result = new ServiceGroupResponse { RawXml = xml };

            // Parse participant identifier
            var participantIdElement = root.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "ParticipantIdentifier");

            if (participantIdElement != null)
            {
                var scheme = participantIdElement.Attribute("scheme")?.Value
                    ?? participantIdElement.Attribute(XName.Get("scheme"))?.Value
                    ?? SimpleParticipantIdentifier.DefaultScheme;
                var value = participantIdElement.Value;
                result.ParticipantIdentifier = new SimpleParticipantIdentifier(scheme, value);
            }

            // Parse service metadata references
            var refElements = root.Descendants()
                .Where(e => e.Name.LocalName == "ServiceMetadataReference");

            foreach (var refElement in refElements)
            {
                var href = refElement.Attribute("href")?.Value
                    ?? refElement.Attribute(XName.Get("href"))?.Value;

                if (!string.IsNullOrEmpty(href))
                {
                    result.ServiceMetadataReferences.Add(new ServiceMetadataReference { Href = href });
                }
            }

            // Parse extension
            var extensionElement = root.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Extension");
            if (extensionElement != null)
            {
                result.Extension = extensionElement.ToString();
            }

            return result;
        }
        catch
        {
            return null;
        }
    }
}

/// <summary>
/// Reference to a service metadata document
/// </summary>
public class ServiceMetadataReference
{
    /// <summary>
    /// The URL to the service metadata
    /// </summary>
    public string Href { get; set; } = string.Empty;

    /// <summary>
    /// Extracts the document type identifier from the href
    /// </summary>
    public IDocumentTypeIdentifier? GetDocumentTypeIdentifier()
    {
        try
        {
            // URL format: .../services/{documentTypeId}
            var uri = new Uri(Href);
            var segments = uri.Segments;
            if (segments.Length >= 2)
            {
                var lastSegment = Uri.UnescapeDataString(segments[^1].TrimEnd('/'));
                if (SimpleDocumentTypeIdentifier.TryParse(lastSegment, out var docType))
                {
                    return docType;
                }
            }
        }
        catch
        {
            // Ignore parsing errors
        }
        return null;
    }
}
