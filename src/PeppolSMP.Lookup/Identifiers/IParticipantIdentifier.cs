namespace PeppolSMP.Lookup.Identifiers;

/// <summary>
/// Interface for participant identifiers.
/// Port of com.helger.peppolid.IParticipantIdentifier from peppol-commons.
/// </summary>
public interface IParticipantIdentifier : IIdentifier
{
    /// <summary>
    /// Checks if the passed participant identifier has the same scheme and value as this identifier.
    /// </summary>
    bool HasSameContent(IParticipantIdentifier? other)
    {
        if (other is null) return false;
        return HasScheme(other.Scheme) && HasValue(other.Value);
    }
}
