namespace PeppolSMP.Lookup.Identifiers;

/// <summary>
/// Interface for document type identifiers.
/// Port of com.helger.peppolid.IDocumentTypeIdentifier from peppol-commons.
/// </summary>
public interface IDocumentTypeIdentifier : IIdentifier
{
    /// <summary>
    /// Checks if the passed document type identifier has the same scheme and value as this identifier.
    /// </summary>
    bool HasSameContent(IDocumentTypeIdentifier? other)
    {
        if (other is null) return false;
        return HasScheme(other.Scheme) && HasValue(other.Value);
    }
}
