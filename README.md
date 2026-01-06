# Peppol SMP - .NET 8 Implementation

A .NET 8 implementation of the Peppol Service Metadata Publisher (SMP) API, inspired by [phoss-smp](https://github.com/phax/phoss-smp).

## Overview

This project provides a complete SMP server implementation supporting:
- **Service Group Management** - Register and manage participants
- **Service Metadata** - Define document types, processes, and endpoints
- **Business Cards** - Manage business entity information for the Peppol Directory
- **REST API** - Full REST API compatible with Peppol SMP specifications

## Project Structure

```
PeppolSMP/
├── src/
│   ├── PeppolSMP.Core/           # Domain models and business logic
│   │   ├── Domain/
│   │   │   ├── Identifiers/      # ParticipantIdentifier, DocumentTypeIdentifier, ProcessIdentifier
│   │   │   ├── ServiceGroup/     # Service group entities
│   │   │   ├── ServiceInfo/      # Service metadata, processes, endpoints
│   │   │   └── BusinessCard/     # Business card entities
│   │   └── Storage/              # Data access interfaces and implementations
│   │       └── InMemory/         # In-memory storage implementation
│   ├── PeppolSMP.Api/            # ASP.NET Core Web API
│   │   ├── Controllers/          # REST API controllers
│   │   ├── DTOs/                 # Data transfer objects
│   │   └── Authentication/       # Basic Auth and Bearer Token support
│   └── PeppolSMP.Client/         # Console client application
└── PeppolSMP.sln                 # Solution file
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK

### Running the API

```bash
cd src/PeppolSMP.Api
dotnet run
```

The API will start at `http://localhost:5000`. Access Swagger UI at `http://localhost:5000/swagger`.

**Default credentials:** `admin` / `admin`

### Running the Console Client

```bash
cd src/PeppolSMP.Client
dotnet run
```

Or specify a custom API URL:

```bash
dotnet run -- http://localhost:5000
```

## API Endpoints

### Service Group API

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/{serviceGroupId}` | Get service group | No |
| GET | `/complete/{serviceGroupId}` | Get complete service group with all metadata | No |
| PUT | `/{serviceGroupId}` | Create/update service group | Yes |
| DELETE | `/{serviceGroupId}` | Delete service group | Yes |
| GET | `/list` | List all service groups | No |

### Service Metadata API

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/{serviceGroupId}/services/{documentTypeId}` | Get service metadata | No |
| PUT | `/{serviceGroupId}/services/{documentTypeId}` | Create/update service metadata | Yes |
| DELETE | `/{serviceGroupId}/services/{documentTypeId}` | Delete service metadata | Yes |
| DELETE | `/{serviceGroupId}/services` | Delete all service metadata | Yes |

### Business Card API

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/businesscard/{serviceGroupId}` | Get business card | No |
| PUT | `/businesscard/{serviceGroupId}` | Create/update business card | Yes |
| DELETE | `/businesscard/{serviceGroupId}` | Delete business card | Yes |
| GET | `/businesscard` | List all business cards | No |

### Status API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/status` | Get server status and statistics |
| GET | `/status/health` | Health check |

## Authentication

The API supports two authentication methods:

### Basic Authentication
```
Authorization: Basic base64(username:password)
```

### Bearer Token
```
Authorization: Bearer base64(username:password)
```

## Identifier Format

Identifiers follow the Peppol format: `scheme::value`

Examples:
- **Participant ID:** `iso6523-actorid-upis::0088:1234567890123`
- **Document Type ID:** `busdox-docid-qns::urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##...`
- **Process ID:** `cenbii-procid-ubl::urn:fdc:peppol.eu:2017:poacc:billing:01:1.0`

## Example Usage

### Create a Service Group

```bash
curl -X PUT "http://localhost:5000/iso6523-actorid-upis%3A%3A0088%3A1234567890123" \
  -H "Authorization: Basic YWRtaW46YWRtaW4=" \
  -H "Content-Type: application/json" \
  -d '{
    "participantIdentifierScheme": "iso6523-actorid-upis",
    "participantIdentifierValue": "0088:1234567890123"
  }'
```

### Get Service Group

```bash
curl "http://localhost:5000/iso6523-actorid-upis%3A%3A0088%3A1234567890123"
```

## Features

- **In-Memory Storage** - Fast, thread-safe storage (data persists only during runtime)
- **Swagger/OpenAPI** - Interactive API documentation
- **CORS Support** - Cross-origin requests enabled
- **Logging** - Built-in logging support

## Roadmap

- [ ] Persistent storage (SQL Server, PostgreSQL, SQLite)
- [ ] SML (Service Metadata Locator) integration
- [ ] XML format support (alongside JSON)
- [ ] BDXR SMP 2.0 support
- [ ] Participant migration API
- [ ] Export/Import functionality

## License

This project is open source. See the original [phoss-smp](https://github.com/phax/phoss-smp) project for reference.

## Acknowledgments

Inspired by [phoss-smp](https://github.com/phax/phoss-smp) by Philip Helger - the most widely used SMP implementation in the Peppol network.
