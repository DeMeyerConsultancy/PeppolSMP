namespace PeppolSMP.Lookup.Identifiers;

/// <summary>
/// Interface for process identifiers.
/// Port of com.helger.peppolid.IProcessIdentifier from peppol-commons.
/// </summary>
public interface IProcessIdentifier : IIdentifier
{
    /// <summary>
    /// Checks if the passed process identifier has the same scheme and value as this identifier.
    /// </summary>
    bool HasSameContent(IProcessIdentifier? other)
    {
        if (other is null) return false;
        return HasScheme(other.Scheme) && HasValue(other.Value);
    }
}
