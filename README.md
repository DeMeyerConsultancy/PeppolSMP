# Peppol SMP - .NET 8 Implementation

A .NET 8 implementation of the Peppol Service Metadata Publisher (SMP) components, ported from:
- [phoss-smp](https://github.com/phax/phoss-smp) - SMP Server
- [peppol-commons](https://github.com/phax/peppol-commons) - SMP Client / Lookup

## Projects

| Project | Description |
|---------|-------------|
| **PeppolSMP.Lookup** | SMP Client library for looking up participants (port of peppol-smp-client) |
| **PeppolSMP.LookupClient** | Console application to check if an organization is registered on Peppol |
| **PeppolSMP.Core** | Domain models for SMP Server |
| **PeppolSMP.Api** | SMP Server Web API (port of phoss-smp) |
| **PeppolSMP.Client** | Console client for the SMP Server API |

---

## Quick Start: Check if an Organization is Registered

### Run the Lookup Client

```bash
cd src/PeppolSMP.LookupClient
dotnet run -- 0208:BE0123456789
```

### Command Line Options

```bash
# Check Belgian company by VAT (Production)
dotnet run -- 0208:BE0123456789

# Check on Test environment
dotnet run -- --test 0208:BE0123456789

# Full identifier format
dotnet run -- iso6523-actorid-upis::0208:BE0123456789

# Interactive mode
dotnet run
```

### Common Scheme Codes

| Country | Scheme | Format | Example |
|---------|--------|--------|---------|
| Belgium | 0208 | VAT | `0208:BE0123456789` |
| Netherlands | 0106 | KvK | `0106:12345678` |
| Germany | 0204 | VAT | `0204:DE123456789` |
| France | 0009 | SIRET | `0009:12345678901234` |
| International | 0088 | GLN | `0088:1234567890123` |
| Netherlands | 9925 | BTW | `9925:NL123456789B01` |

---

## Using the Lookup Library in Your Code

```csharp
using PeppolSMP.Lookup;
using PeppolSMP.Lookup.Identifiers;

// Create lookup service for Production
var lookup = PeppolLookupService.CreateForProduction();

// Or for Test environment
// var lookup = PeppolLookupService.CreateForTest();

// Check if participant is registered
var result = await lookup.LookupParticipantAsync("iso6523-actorid-upis::0208:BE0123456789");

if (result.IsRegistered)
{
    Console.WriteLine($"Participant is registered!");
    Console.WriteLine($"SMP: {result.SmpUri}");
    Console.WriteLine($"Document types: {result.DocumentTypeCount}");
}
else
{
    Console.WriteLine($"Not registered: {result.ErrorMessage}");
}
```

### Using the SMP Client Directly

```csharp
using PeppolSMP.Lookup.Client;
using PeppolSMP.Lookup.Identifiers;

var participantId = new SimpleParticipantIdentifier("iso6523-actorid-upis", "0208:BE0123456789");

// Create client for Production
using var client = await SMPClientReadOnly.CreateForProductionAsync(participantId);

// Get service group
var serviceGroup = await client.GetServiceGroupOrNullAsync(participantId);

// Get specific endpoint
var docType = new SimpleDocumentTypeIdentifier("busdox-docid-qns", "urn:oasis:...");
var processId = new SimpleProcessIdentifier("cenbii-procid-ubl", "urn:fdc:peppol.eu:...");
var endpoint = await client.GetEndpointAsync(participantId, docType, processId, "peppol-transport-as4-v2_0");
```

---

## How Peppol Lookup Works

1. **Hash** the participant identifier using SHA-256 (or MD5 for legacy)
2. **Query SML DNS** (Service Metadata Locator) to find the SMP
3. **Query SMP** (Service Metadata Publisher) for participant details

```
Participant ID: iso6523-actorid-upis::0208:BE0123456789
        |
   SHA-256 Hash + Base32 encoding
        |
   DNS: {hash}.iso6523-actorid-upis.edelivery.tech.ec.europa.eu
        |
   NAPTR/A record -> SMP URL
        |
   HTTP GET to SMP -> ServiceGroup XML
```

### SML Environments

| Environment | Zone |
|-------------|------|
| **Production** | `edelivery.tech.ec.europa.eu` |
| **Test** | `acc.edelivery.tech.ec.europa.eu` |

---

## Project Structure

```
PeppolSMP/
├── src/
│   ├── PeppolSMP.Lookup/           # SMP Client Library
│   │   ├── Identifiers/            # Participant, DocumentType, Process IDs
│   │   ├── Url/                    # URL providers (NAPTR, MD5 legacy)
│   │   ├── Client/                 # SMPClientReadOnly
│   │   ├── Models/                 # ServiceGroup, ServiceMetadata responses
│   │   └── PeppolLookupService.cs  # High-level lookup service
│   │
│   ├── PeppolSMP.LookupClient/     # Console lookup application
│   │
│   ├── PeppolSMP.Core/             # SMP Server domain models
│   │   ├── Domain/
│   │   │   ├── Identifiers/
│   │   │   ├── ServiceGroup/
│   │   │   ├── ServiceInfo/
│   │   │   └── BusinessCard/
│   │   └── Storage/
│   │
│   ├── PeppolSMP.Api/              # SMP Server Web API
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   └── Authentication/
│   │
│   └── PeppolSMP.Client/           # Console client for SMP Server
│
└── PeppolSMP.sln
```

---

## Running the SMP Server (Optional)

If you want to run your own SMP server:

```bash
# Start the API
cd src/PeppolSMP.Api
dotnet run

# API available at http://localhost:5000
# Swagger UI at http://localhost:5000/swagger
# Default credentials: admin / admin
```

---

## SMP Server API Endpoints

### Service Group API

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/{serviceGroupId}` | Get service group | No |
| GET | `/complete/{serviceGroupId}` | Get complete service group | No |
| PUT | `/{serviceGroupId}` | Create/update service group | Yes |
| DELETE | `/{serviceGroupId}` | Delete service group | Yes |

### Service Metadata API

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/{serviceGroupId}/services/{documentTypeId}` | Get service metadata | No |
| PUT | `/{serviceGroupId}/services/{documentTypeId}` | Create/update metadata | Yes |
| DELETE | `/{serviceGroupId}/services/{documentTypeId}` | Delete metadata | Yes |

### Business Card API

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/businesscard/{serviceGroupId}` | Get business card | No |
| PUT | `/businesscard/{serviceGroupId}` | Create/update business card | Yes |
| DELETE | `/businesscard/{serviceGroupId}` | Delete business card | Yes |

---

## Dependencies

| Package | Purpose |
|---------|---------|
| DnsClient | DNS lookups (NAPTR, A, CNAME) |
| SimpleBase | Base32 encoding for SHA-256 hashes |

---

## References

- [phoss-smp](https://github.com/phax/phoss-smp) - Original Java SMP Server
- [peppol-commons](https://github.com/phax/peppol-commons) - Original Java SMP Client
- [Peppol Directory](https://directory.peppol.eu) - Optional business card directory
- [Peppol Policy for Identifiers](https://docs.peppol.eu) - Specification documents

## License

This project is open source. See the original repositories for license details.

## Acknowledgments

Ported from the work of Philip Helger ([phax](https://github.com/phax)) - maintainer of the most widely used SMP implementation in the Peppol network.
