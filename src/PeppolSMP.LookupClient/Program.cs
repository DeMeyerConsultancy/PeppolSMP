using PeppolSMP.Lookup;
using PeppolSMP.Lookup.Identifiers;
using PeppolSMP.Lookup.Url;

Console.WriteLine("=================================================");
Console.WriteLine("  Peppol Participant Lookup Tool");
Console.WriteLine("  .NET port of peppol-commons/peppol-smp-client");
Console.WriteLine("=================================================");
Console.WriteLine();

// Parse command line arguments
var useProduction = true;
string? participantId = null;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i].ToLower())
    {
        case "--test":
        case "-t":
            useProduction = false;
            break;
        case "--prod":
        case "-p":
            useProduction = true;
            break;
        case "--help":
        case "-h":
            ShowHelp();
            return 0;
        default:
            if (!args[i].StartsWith("-"))
                participantId = args[i];
            break;
    }
}

// Interactive mode if no participant ID provided
if (string.IsNullOrEmpty(participantId))
{
    Console.WriteLine("Enter participant identifier to lookup:");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  iso6523-actorid-upis::0208:BE0123456789  (Belgian VAT)");
    Console.WriteLine("  iso6523-actorid-upis::0106:12345678     (Dutch KvK)");
    Console.WriteLine("  iso6523-actorid-upis::0088:1234567890123 (GLN)");
    Console.WriteLine();
    Console.Write("Participant ID: ");
    participantId = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(participantId))
    {
        Console.WriteLine("No participant ID provided. Exiting.");
        return 1;
    }
}

// Create lookup service
var environment = useProduction ? "Production" : "Test";
var smlZone = useProduction ? SMLConfiguration.PEPPOL_PRODUCTION : SMLConfiguration.PEPPOL_TEST;

Console.WriteLine($"Environment: Peppol {environment}");
Console.WriteLine($"SML Zone: {smlZone}");
Console.WriteLine();

var lookupService = new PeppolLookupService(smlZone);

// Parse the participant ID
IParticipantIdentifier parsedId;
if (participantId.Contains("::"))
{
    // Full format: scheme::value
    if (!SimpleParticipantIdentifier.TryParse(participantId, out var parsed) || parsed == null)
    {
        Console.WriteLine($"ERROR: Invalid participant identifier format: {participantId}");
        Console.WriteLine("Expected format: scheme::value (e.g., iso6523-actorid-upis::0208:BE0123456789)");
        return 1;
    }
    parsedId = parsed;
}
else if (participantId.Contains(":"))
{
    // Short format: schemeCode:identifier (e.g., 0208:BE0123456789)
    parsedId = SimpleParticipantIdentifier.CreateWithDefaultScheme(participantId);
}
else
{
    Console.WriteLine($"ERROR: Invalid participant identifier format: {participantId}");
    Console.WriteLine("Expected format: scheme::value or schemeCode:identifier");
    return 1;
}

Console.WriteLine($"Looking up: {parsedId}");
Console.WriteLine();

try
{
    var result = await lookupService.LookupParticipantAsync(parsedId);

    Console.WriteLine("─────────────────────────────────────────────────");
    Console.WriteLine($"RESULT: {(result.IsRegistered ? "REGISTERED" : "NOT REGISTERED")}");
    Console.WriteLine("─────────────────────────────────────────────────");
    Console.WriteLine();

    Console.WriteLine($"Participant ID:  {result.ParticipantId}");
    Console.WriteLine($"Scheme:          {result.Scheme}");
    Console.WriteLine($"Value:           {result.Value}");
    Console.WriteLine($"DNS Name:        {result.DnsName}");

    if (result.IsRegistered)
    {
        Console.WriteLine($"SMP URI:         {result.SmpUri}");
        Console.WriteLine($"Document Types:  {result.DocumentTypeCount}");
        Console.WriteLine();

        if (result.DocumentTypes.Count > 0)
        {
            Console.WriteLine("Supported Document Types:");
            foreach (var docType in result.DocumentTypes)
            {
                Console.WriteLine($"  - {docType}");
            }
        }
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {result.ErrorMessage}");
    }

    Console.WriteLine();
    return result.IsRegistered ? 0 : 1;
}
catch (Exception ex)
{
    Console.WriteLine($"ERROR: {ex.Message}");
    Console.WriteLine();
    Console.WriteLine("Stack trace:");
    Console.WriteLine(ex.StackTrace);
    return 2;
}

void ShowHelp()
{
    Console.WriteLine("Usage: PeppolSMP.LookupClient [options] [participant-id]");
    Console.WriteLine();
    Console.WriteLine("Options:");
    Console.WriteLine("  -p, --prod    Use Peppol Production environment (default)");
    Console.WriteLine("  -t, --test    Use Peppol Test environment");
    Console.WriteLine("  -h, --help    Show this help message");
    Console.WriteLine();
    Console.WriteLine("Participant ID formats:");
    Console.WriteLine("  scheme::value         Full format (e.g., iso6523-actorid-upis::0208:BE0123456789)");
    Console.WriteLine("  schemeCode:identifier Short format (e.g., 0208:BE0123456789)");
    Console.WriteLine();
    Console.WriteLine("Common scheme codes:");
    Console.WriteLine("  0208  Belgian VAT (BE0123456789)");
    Console.WriteLine("  0106  Dutch KvK (12345678)");
    Console.WriteLine("  0204  German VAT (DE123456789)");
    Console.WriteLine("  0009  French SIRET (12345678901234)");
    Console.WriteLine("  0088  GLN (1234567890123)");
    Console.WriteLine("  9925  Dutch BTW (NL123456789B01)");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  PeppolSMP.LookupClient 0208:BE0123456789");
    Console.WriteLine("  PeppolSMP.LookupClient --test iso6523-actorid-upis::0088:1234567890123");
}
