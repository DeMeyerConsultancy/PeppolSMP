using PeppolSMP.Lookup.Identifiers;

namespace PeppolSMP.Lookup.Url;

/// <summary>
/// Interface for SMP URL providers.
/// Port of com.helger.smpclient.url.ISMPURLProvider from peppol-commons.
/// </summary>
public interface ISMPURLProvider
{
    /// <summary>
    /// Get the DNS name of the SMP for a given participant identifier.
    /// </summary>
    /// <param name="participantId">The participant identifier</param>
    /// <param name="smlZoneName">The SML zone name (e.g., "edelivery.tech.ec.europa.eu.")</param>
    /// <returns>The DNS name to query</returns>
    string GetDNSNameOfParticipant(IParticipantIdentifier participantId, string smlZoneName);

    /// <summary>
    /// Get the SMP URI of a participant.
    /// </summary>
    /// <param name="participantId">The participant identifier</param>
    /// <param name="smlZoneName">The SML zone name</param>
    /// <returns>The resolved SMP URI</returns>
    Task<Uri> GetSMPURIOfParticipantAsync(IParticipantIdentifier participantId, string smlZoneName);
}
