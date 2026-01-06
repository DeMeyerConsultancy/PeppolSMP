using System.Text.Json;
using PeppolSMP.Client;

Console.WriteLine("=================================================");
Console.WriteLine("  Peppol SMP Client - Demo Application");
Console.WriteLine("=================================================");
Console.WriteLine();

// Configuration
var baseUrl = args.Length > 0 ? args[0] : "http://localhost:5000";
var username = "admin";
var password = "admin";

Console.WriteLine($"Connecting to SMP at: {baseUrl}");
Console.WriteLine($"Using credentials: {username} / {password}");
Console.WriteLine();

using var client = new SmpClient(baseUrl, username, password);

try
{
    // 1. Health Check
    Console.WriteLine("1. Performing health check...");
    var isHealthy = await client.HealthCheckAsync();
    Console.WriteLine($"   Health status: {(isHealthy ? "OK" : "FAILED")}");
    Console.WriteLine();

    if (!isHealthy)
    {
        Console.WriteLine("ERROR: Server is not healthy. Make sure the API is running.");
        Console.WriteLine("Start the API with: dotnet run --project src/PeppolSMP.Api");
        return 1;
    }

    // 2. Get Server Status
    Console.WriteLine("2. Getting server status...");
    var status = await client.GetStatusAsync();
    Console.WriteLine($"   Server status: {JsonSerializer.Serialize(status, new JsonSerializerOptions { WriteIndented = true })}");
    Console.WriteLine();

    // 3. Create a Service Group
    var participantId = "iso6523-actorid-upis::0088:1234567890123";
    Console.WriteLine($"3. Creating service group for: {participantId}");

    var serviceGroup = new
    {
        participantIdentifierScheme = "iso6523-actorid-upis",
        participantIdentifierValue = "0088:1234567890123"
    };

    var createdServiceGroup = await client.CreateServiceGroupAsync(participantId, serviceGroup);
    Console.WriteLine($"   Created: {JsonSerializer.Serialize(createdServiceGroup, new JsonSerializerOptions { WriteIndented = true })}");
    Console.WriteLine();

    // 4. Create Service Metadata
    var documentTypeId = "busdox-docid-qns::urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1";
    Console.WriteLine($"4. Creating service metadata for document type...");

    var serviceMetadata = new
    {
        participantIdentifier = new { scheme = "iso6523-actorid-upis", value = "0088:1234567890123" },
        documentTypeIdentifier = new { scheme = "busdox-docid-qns", value = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1" },
        processes = new[]
        {
            new
            {
                processIdentifier = new { scheme = "cenbii-procid-ubl", value = "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0" },
                endpoints = new[]
                {
                    new
                    {
                        transportProfile = "peppol-transport-as4-v2_0",
                        endpointReference = "https://ap.example.com/as4",
                        requireBusinessLevelSignature = false,
                        certificate = "MIIBkTCB+wIJAKHBfpegPjMBMA0GCSqGSIb3DQEBCwUAMBExDzANBgNVBAMMBnVudXNlZDAeFw0yMzAxMDEwMDAwMDBaFw0yNDAxMDEwMDAwMDBaMBExDzANBgNVBAMMBnVudXNlZDBcMA0GCSqGSIb3DQEBAQUAA0sAMEgCQQC5K0PH+v7xHzeB8jAwT7K1HXNG1Np7K/qN7F+NBEq5QNT6OWwYGy1h/6VQ5z+h4aZ+o3FH6mH1Qc0LbGX0fNWlAgMBAAEwDQYJKoZIhvcNAQELBQADQQBfO/jzBoSmHJqOQIwJY7p3a1iEBf9K0Qe4LLGA4fQi9bvXQkqwT7VKNABpBv+9FsnKJfAHN9hHnHC1iV5t+/yb",
                        serviceDescription = "Peppol AS4 Access Point",
                        technicalContactUrl = "mailto:support@example.com",
                        serviceActivationDate = DateTime.UtcNow,
                        serviceExpirationDate = DateTime.UtcNow.AddYears(1)
                    }
                }
            }
        }
    };

    var createdMetadata = await client.CreateServiceMetadataAsync(participantId, documentTypeId, serviceMetadata);
    Console.WriteLine($"   Created service metadata with {createdMetadata.GetProperty("processes").GetArrayLength()} process(es)");
    Console.WriteLine();

    // 5. Create Business Card
    Console.WriteLine("5. Creating business card...");

    var businessCard = new
    {
        participantIdentifier = new { scheme = "iso6523-actorid-upis", value = "0088:1234567890123" },
        entities = new[]
        {
            new
            {
                names = new[] { new { name = "Example Company Ltd", languageCode = "en" } },
                countryCode = "BE",
                geographicalInformation = "Brussels, Belgium",
                identifiers = new[] { new { scheme = "VAT", value = "BE0123456789" } },
                websiteUrls = new[] { "https://www.example.com" },
                contacts = new[]
                {
                    new
                    {
                        type = "Technical",
                        name = "John Doe",
                        email = "john.doe@example.com",
                        phoneNumber = "+32 2 123 45 67"
                    }
                },
                additionalInformation = "Leading provider of electronic invoicing solutions",
                registrationDate = "2020-01-15"
            }
        }
    };

    var createdBusinessCard = await client.CreateBusinessCardAsync(participantId, businessCard);
    Console.WriteLine($"   Created business card with {createdBusinessCard.GetProperty("entities").GetArrayLength()} entity(ies)");
    Console.WriteLine();

    // 6. Retrieve Complete Service Group
    Console.WriteLine("6. Retrieving complete service group...");
    var completeServiceGroup = await client.GetCompleteServiceGroupAsync(participantId);
    if (completeServiceGroup.HasValue)
    {
        Console.WriteLine($"   Complete service group:");
        Console.WriteLine($"   {JsonSerializer.Serialize(completeServiceGroup.Value, new JsonSerializerOptions { WriteIndented = true })}");
    }
    Console.WriteLine();

    // 7. List All Service Groups
    Console.WriteLine("7. Listing all service groups...");
    var allServiceGroups = await client.ListServiceGroupsAsync();
    Console.WriteLine($"   Found {allServiceGroups.GetArrayLength()} service group(s)");
    Console.WriteLine();

    // 8. Get Updated Status
    Console.WriteLine("8. Getting updated server status...");
    var updatedStatus = await client.GetStatusAsync();
    var stats = updatedStatus.GetProperty("statistics");
    Console.WriteLine($"   Service Groups: {stats.GetProperty("serviceGroupCount")}");
    Console.WriteLine($"   Business Cards: {stats.GetProperty("businessCardCount")}");
    Console.WriteLine($"   Total Endpoints: {stats.GetProperty("totalEndpoints")}");
    Console.WriteLine();

    // 9. Cleanup (optional - comment out to keep data)
    Console.WriteLine("9. Cleaning up (deleting test data)...");
    await client.DeleteServiceGroupAsync(participantId);
    Console.WriteLine("   Test data deleted successfully");
    Console.WriteLine();

    Console.WriteLine("=================================================");
    Console.WriteLine("  Demo completed successfully!");
    Console.WriteLine("=================================================");

    return 0;
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"ERROR: HTTP request failed - {ex.Message}");
    Console.WriteLine("Make sure the SMP API is running at the specified URL.");
    return 1;
}
catch (Exception ex)
{
    Console.WriteLine($"ERROR: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
    return 1;
}
