using System.Security.Cryptography;
using System.Text;
using DnsClient;
using DnsClient.Protocol;
using PeppolSMP.Lookup.Identifiers;
using SimpleBase;

namespace PeppolSMP.Lookup.Url;

/// <summary>
/// Current Peppol URL provider using SHA-256 hashing and NAPTR DNS records.
/// Port of com.helger.smpclient.url.PeppolNaptrURLProvider from peppol-commons.
///
/// Implements Peppol Policy for use of Identifiers v4.4.0.
/// URL format: strip-trailing(base32(sha256(lowercase(ID-VALUE))),"=") + "." + ID-SCHEME + "." + SML-ZONE-NAME
/// </summary>
public class PeppolNaptrURLProvider : ISMPURLProvider
{
    /// <summary>
    /// The NAPTR service name for SMP lookups
    /// </summary>
    public const string NAPTR_SERVICE_NAME = "Meta:SMP";

    /// <summary>
    /// Singleton instance
    /// </summary>
    public static readonly PeppolNaptrURLProvider Instance = new();

    private readonly ILookupClient? _dnsClient;
    private readonly bool _useDnsCache;

    /// <summary>
    /// Creates a new instance with default settings
    /// </summary>
    public PeppolNaptrURLProvider() : this(null, false)
    {
    }

    /// <summary>
    /// Creates a new instance with custom DNS client
    /// </summary>
    public PeppolNaptrURLProvider(ILookupClient? dnsClient, bool useDnsCache = false)
    {
        _dnsClient = dnsClient;
        _useDnsCache = useDnsCache;
    }

    /// <summary>
    /// Gets the SHA-256 hash as a Base32 string (without padding).
    /// </summary>
    public static string GetHashValueStringRepresentation(byte[] hashBytes)
    {
        // Base32 encode and remove padding (=)
        var base32 = Base32.Rfc4648.Encode(hashBytes).ToLowerInvariant();
        return base32.TrimEnd('=');
    }

    /// <summary>
    /// Computes the SHA-256 hash of the identifier value.
    /// </summary>
    protected virtual byte[] ComputeHash(string value)
    {
        return SHA256.HashData(Encoding.UTF8.GetBytes(value.ToLowerInvariant()));
    }

    /// <summary>
    /// Get the DNS name of the SMP for a given participant identifier.
    /// Format: {base32sha256hash}.{scheme}.{smlZone}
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

        // Compute SHA-256 hash of the lowercase value
        var hashBytes = ComputeHash(value);
        var hashBase32 = GetHashValueStringRepresentation(hashBytes);

        // Build DNS name: {hash}.{scheme}.{smlZone}
        return $"{hashBase32}.{scheme}.{smlZoneName}";
    }

    /// <summary>
    /// Get the SMP URI of a participant by resolving NAPTR DNS records.
    /// </summary>
    public async Task<Uri> GetSMPURIOfParticipantAsync(IParticipantIdentifier participantId, string smlZoneName)
    {
        var dnsName = GetDNSNameOfParticipant(participantId, smlZoneName);

        // Remove trailing dot for queries
        var hostname = dnsName.TrimEnd('.');

        var client = _dnsClient ?? new LookupClient();

        try
        {
            // First try NAPTR lookup
            var naptrResult = await client.QueryAsync(hostname, QueryType.NAPTR);

            if (naptrResult.Answers.NaptrRecords().Any())
            {
                // Find the SMP service NAPTR record
                var smpNaptr = naptrResult.Answers
                    .NaptrRecords()
                    .FirstOrDefault(r => r.Services.Contains(NAPTR_SERVICE_NAME, StringComparison.OrdinalIgnoreCase));

                if (smpNaptr != null)
                {
                    // The replacement field contains the target hostname or URI
                    var replacement = smpNaptr.Replacement.Value.TrimEnd('.');

                    // If it's a regex replacement, apply it
                    if (!string.IsNullOrEmpty(smpNaptr.Regexp))
                    {
                        // NAPTR regex format: !pattern!replacement!
                        var regex = smpNaptr.Regexp;
                        if (regex.StartsWith('!') && regex.Count(c => c == '!') >= 2)
                        {
                            var parts = regex.Split('!');
                            if (parts.Length >= 3)
                            {
                                var pattern = parts[1];
                                var replace = parts[2];
                                // The replacement typically contains the full URI
                                if (Uri.TryCreate(replace, UriKind.Absolute, out var regexUri))
                                {
                                    return regexUri;
                                }
                            }
                        }
                    }

                    // Try to use replacement as URI or hostname
                    if (Uri.TryCreate(replacement, UriKind.Absolute, out var naptrUri))
                    {
                        return naptrUri;
                    }

                    // Fall back to constructing URI from replacement hostname
                    return new Uri($"http://{replacement}/");
                }
            }

            // Fall back to CNAME/A record lookup
            var aResult = await client.QueryAsync(hostname, QueryType.A);
            if (aResult.Answers.ARecords().Any())
            {
                // DNS resolved, construct URI from original hostname
                return new Uri($"http://{hostname}/");
            }

            // Try CNAME
            var cnameResult = await client.QueryAsync(hostname, QueryType.CNAME);
            if (cnameResult.Answers.CnameRecords().Any())
            {
                var cname = cnameResult.Answers.CnameRecords().First().CanonicalName.Value.TrimEnd('.');
                return new Uri($"http://{cname}/");
            }

            throw new SMPDNSResolutionException($"No DNS records found for {hostname}");
        }
        catch (DnsResponseException ex)
        {
            throw new SMPDNSResolutionException($"DNS query failed for {hostname}: {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is not SMPDNSResolutionException)
        {
            throw new SMPDNSResolutionException($"Failed to resolve SMP URI for {hostname}: {ex.Message}", ex);
        }
    }
}
