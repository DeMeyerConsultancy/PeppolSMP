using System.Security.Cryptography;
using System.Text;
using PeppolSMP.Lookup.Identifiers;

namespace PeppolSMP.Lookup.Url;

/// <summary>
/// Legacy Peppol URL provider using MD5 hashing.
/// Port of com.helger.smpclient.url.PeppolURLProvider from peppol-commons.
///
/// NOTE: This is deprecated since Policy v4.4.0. Use PeppolNaptrURLProvider instead.
/// URL format: "B-" + hexstring(md5(lowercase(ID-VALUE))) + "." + ID-SCHEME + "." + SML-ZONE-NAME
/// </summary>
[Obsolete("Use PeppolNaptrURLProvider instead. This class is deprecated since Peppol Policy v4.4.0")]
public class PeppolURLProvider : ISMPURLProvider
{
    /// <summary>
    /// Singleton instance
    /// </summary>
    public static readonly PeppolURLProvider Instance = new();

    /// <summary>
    /// Gets the MD5 hash as a lowercase hex string.
    /// </summary>
    public static string GetHashValueStringRepresentation(byte[] hashBytes)
    {
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    /// <summary>
    /// Computes the MD5 hash of the identifier value.
    /// </summary>
    protected virtual byte[] ComputeHash(string value)
    {
        return MD5.HashData(Encoding.UTF8.GetBytes(value.ToLowerInvariant()));
    }

    /// <summary>
    /// Get the DNS name of the SMP for a given participant identifier.
    /// Format: B-{md5hash}.{scheme}.{smlZone}
    /// </summary>
    public string GetDNSNameOfParticipant(IParticipantIdentifier participantId, string smlZoneName)
    {
        if (participantId == null)
            throw new ArgumentNullException(nameof(participantId));
        if (string.IsNullOrEmpty(smlZoneName))
            throw new ArgumentException("SML zone name cannot be null or empty", nameof(smlZoneName));

        // Ensure zone ends with a dot
        if (!smlZoneName.EndsWith('.'))
            smlZoneName += ".";

        var scheme = participantId.Scheme.ToLowerInvariant();
        var value = participantId.Value.ToLowerInvariant();

        // Compute MD5 hash of the value
        var hashBytes = ComputeHash(value);
        var hashHex = GetHashValueStringRepresentation(hashBytes);

        // Build DNS name: B-{hash}.{scheme}.{smlZone}
        return $"b-{hashHex}.{scheme}.{smlZoneName}";
    }

    /// <summary>
    /// Get the SMP URI of a participant by resolving the DNS name.
    /// </summary>
    public async Task<Uri> GetSMPURIOfParticipantAsync(IParticipantIdentifier participantId, string smlZoneName)
    {
        var dnsName = GetDNSNameOfParticipant(participantId, smlZoneName);

        // Remove trailing dot for URI construction
        var hostname = dnsName.TrimEnd('.');

        // Try to resolve DNS to verify existence
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(hostname);
            if (addresses.Length == 0)
                throw new SMPDNSResolutionException($"No DNS records found for {hostname}");
        }
        catch (Exception ex) when (ex is not SMPDNSResolutionException)
        {
            throw new SMPDNSResolutionException($"Failed to resolve DNS for {hostname}: {ex.Message}", ex);
        }

        // Return HTTP URI (legacy systems used HTTP on port 80)
        return new Uri($"http://{hostname}/");
    }
}

/// <summary>
/// Exception thrown when DNS resolution fails
/// </summary>
public class SMPDNSResolutionException : Exception
{
    public SMPDNSResolutionException(string message) : base(message) { }
    public SMPDNSResolutionException(string message, Exception innerException) : base(message, innerException) { }
}
