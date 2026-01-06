namespace PeppolSMP.Lookup.Url;

/// <summary>
/// Configuration for SML (Service Metadata Locator) zones.
/// Port of SML zone configuration from peppol-commons.
/// </summary>
public static class SMLConfiguration
{
    /// <summary>
    /// Peppol Production SML zone
    /// </summary>
    public const string PEPPOL_PRODUCTION = "edelivery.tech.ec.europa.eu.";

    /// <summary>
    /// Peppol Test/Acceptance SML zone
    /// </summary>
    public const string PEPPOL_TEST = "acc.edelivery.tech.ec.europa.eu.";

    /// <summary>
    /// OpenPeppol Test SML zone (SMK - Service Metadata Keeper)
    /// </summary>
    public const string OPENPEPPOL_TEST = "smk.peppolcentral.org.";

    /// <summary>
    /// Pre-defined SML environments
    /// </summary>
    public static class Environments
    {
        public static readonly SMLInfo Production = new(
            "Peppol Production",
            PEPPOL_PRODUCTION,
            "https://edelivery.tech.ec.europa.eu/edelivery-sml",
            true);

        public static readonly SMLInfo Test = new(
            "Peppol Test",
            PEPPOL_TEST,
            "https://acc.edelivery.tech.ec.europa.eu/edelivery-sml",
            false);

        public static readonly SMLInfo OpenPeppolTest = new(
            "OpenPeppol Test (SMK)",
            OPENPEPPOL_TEST,
            "https://smk.peppolcentral.org",
            false);
    }
}

/// <summary>
/// Information about an SML environment
/// </summary>
public record SMLInfo(
    string DisplayName,
    string DnsZone,
    string ManagementServiceUrl,
    bool IsProduction);
