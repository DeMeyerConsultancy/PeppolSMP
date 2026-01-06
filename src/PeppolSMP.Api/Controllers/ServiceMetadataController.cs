using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeppolSMP.Api.DTOs;
using PeppolSMP.Core.Domain.Identifiers;
using PeppolSMP.Core.Domain.ServiceInfo;
using PeppolSMP.Core.Storage;

namespace PeppolSMP.Api.Controllers;

/// <summary>
/// API controller for managing Service Metadata
/// </summary>
[ApiController]
[Route("{serviceGroupId}/services")]
public class ServiceMetadataController : ControllerBase
{
    private readonly ISmpServiceGroupManager _serviceGroupManager;
    private readonly ISmpServiceInformationManager _serviceInfoManager;
    private readonly ILogger<ServiceMetadataController> _logger;

    public ServiceMetadataController(
        ISmpServiceGroupManager serviceGroupManager,
        ISmpServiceInformationManager serviceInfoManager,
        ILogger<ServiceMetadataController> logger)
    {
        _serviceGroupManager = serviceGroupManager;
        _serviceInfoManager = serviceInfoManager;
        _logger = logger;
    }

    /// <summary>
    /// Get service metadata for a specific document type
    /// </summary>
    [HttpGet("{documentTypeId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetServiceMetadata(string serviceGroupId, string documentTypeId)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var docTypeId = DocumentTypeIdentifier.Parse(documentTypeId);

            var serviceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);
            if (serviceGroup == null)
            {
                return NotFound(new { Error = "Service group not found" });
            }

            var serviceInfo = await _serviceInfoManager.GetAsync(participantId, docTypeId);
            if (serviceInfo == null)
            {
                return NotFound(new { Error = "Service metadata not found" });
            }

            var response = MapToDto(serviceInfo);
            return Ok(response);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// Create or update service metadata
    /// </summary>
    [HttpPut("{documentTypeId}")]
    [Authorize]
    public async Task<IActionResult> CreateOrUpdateServiceMetadata(
        string serviceGroupId,
        string documentTypeId,
        [FromBody] ServiceMetadataDto request)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var docTypeId = DocumentTypeIdentifier.Parse(documentTypeId);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

            // Verify service group exists and check ownership
            var serviceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);
            if (serviceGroup == null)
            {
                return NotFound(new { Error = "Service group not found. Create the service group first." });
            }

            if (serviceGroup.OwnerId != userId && !User.IsInRole("admin"))
            {
                return Forbid();
            }

            var serviceInfo = new SmpServiceInformation(participantId, docTypeId)
            {
                Extension = request.Extension
            };

            foreach (var processDto in request.Processes)
            {
                var processId = new ProcessIdentifier(
                    processDto.ProcessIdentifier.Scheme,
                    processDto.ProcessIdentifier.Value);

                var process = new SmpProcess(processId)
                {
                    Extension = processDto.Extension
                };

                foreach (var endpointDto in processDto.Endpoints)
                {
                    var endpoint = new SmpEndpoint
                    {
                        TransportProfile = endpointDto.TransportProfile,
                        EndpointReference = endpointDto.EndpointReference,
                        RequireBusinessLevelSignature = endpointDto.RequireBusinessLevelSignature,
                        MinimumAuthenticationLevel = endpointDto.MinimumAuthenticationLevel,
                        Certificate = endpointDto.Certificate,
                        ServiceDescription = endpointDto.ServiceDescription,
                        TechnicalContactUrl = endpointDto.TechnicalContactUrl,
                        TechnicalInformationUrl = endpointDto.TechnicalInformationUrl,
                        ServiceActivationDate = endpointDto.ServiceActivationDate,
                        ServiceExpirationDate = endpointDto.ServiceExpirationDate,
                        Extension = endpointDto.Extension
                    };

                    process.SetEndpoint(endpoint);
                }

                serviceInfo.SetProcess(process);
            }

            await _serviceInfoManager.CreateOrUpdateAsync(serviceInfo);

            _logger.LogInformation(
                "Service metadata {ServiceGroupId}/{DocumentTypeId} created/updated by {UserId}",
                serviceGroupId, documentTypeId, userId);

            return Ok(MapToDto(serviceInfo));
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// Delete service metadata for a specific document type
    /// </summary>
    [HttpDelete("{documentTypeId}")]
    [Authorize]
    public async Task<IActionResult> DeleteServiceMetadata(string serviceGroupId, string documentTypeId)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var docTypeId = DocumentTypeIdentifier.Parse(documentTypeId);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

            // Verify service group exists and check ownership
            var serviceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);
            if (serviceGroup == null)
            {
                return NotFound(new { Error = "Service group not found" });
            }

            if (serviceGroup.OwnerId != userId && !User.IsInRole("admin"))
            {
                return Forbid();
            }

            var deleted = await _serviceInfoManager.DeleteAsync(participantId, docTypeId);
            if (!deleted)
            {
                return NotFound(new { Error = "Service metadata not found" });
            }

            _logger.LogInformation(
                "Service metadata {ServiceGroupId}/{DocumentTypeId} deleted by {UserId}",
                serviceGroupId, documentTypeId, userId);

            return NoContent();
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// Delete all service metadata for a service group
    /// </summary>
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteAllServiceMetadata(string serviceGroupId)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

            // Verify service group exists and check ownership
            var serviceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);
            if (serviceGroup == null)
            {
                return NotFound(new { Error = "Service group not found" });
            }

            if (serviceGroup.OwnerId != userId && !User.IsInRole("admin"))
            {
                return Forbid();
            }

            var count = await _serviceInfoManager.DeleteAllForParticipantAsync(participantId);

            _logger.LogInformation(
                "All service metadata for {ServiceGroupId} deleted by {UserId} ({Count} entries)",
                serviceGroupId, userId, count);

            return Ok(new { DeletedCount = count });
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid identifier: {ex.Message}" });
        }
    }

    private static ServiceMetadataDto MapToDto(SmpServiceInformation serviceInfo)
    {
        return new ServiceMetadataDto
        {
            ParticipantIdentifier = new IdentifierDto
            {
                Scheme = serviceInfo.ParticipantIdentifier.Scheme,
                Value = serviceInfo.ParticipantIdentifier.Value
            },
            DocumentTypeIdentifier = new IdentifierDto
            {
                Scheme = serviceInfo.DocumentTypeIdentifier.Scheme,
                Value = serviceInfo.DocumentTypeIdentifier.Value
            },
            Extension = serviceInfo.Extension,
            Processes = serviceInfo.Processes.Select(p => new ProcessDto
            {
                ProcessIdentifier = new IdentifierDto
                {
                    Scheme = p.ProcessIdentifier.Scheme,
                    Value = p.ProcessIdentifier.Value
                },
                Extension = p.Extension,
                Endpoints = p.Endpoints.Select(e => new EndpointDto
                {
                    TransportProfile = e.TransportProfile,
                    EndpointReference = e.EndpointReference,
                    RequireBusinessLevelSignature = e.RequireBusinessLevelSignature,
                    MinimumAuthenticationLevel = e.MinimumAuthenticationLevel,
                    Certificate = e.Certificate,
                    ServiceDescription = e.ServiceDescription,
                    TechnicalContactUrl = e.TechnicalContactUrl,
                    TechnicalInformationUrl = e.TechnicalInformationUrl,
                    ServiceActivationDate = e.ServiceActivationDate,
                    ServiceExpirationDate = e.ServiceExpirationDate,
                    Extension = e.Extension
                }).ToList()
            }).ToList()
        };
    }
}
