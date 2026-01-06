using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeppolSMP.Api.DTOs;
using PeppolSMP.Core.Domain.Identifiers;
using PeppolSMP.Core.Domain.ServiceGroup;
using PeppolSMP.Core.Storage;

namespace PeppolSMP.Api.Controllers;

/// <summary>
/// API controller for managing Service Groups
/// </summary>
[ApiController]
[Route("")]
public class ServiceGroupController : ControllerBase
{
    private readonly ISmpServiceGroupManager _serviceGroupManager;
    private readonly ISmpServiceInformationManager _serviceInfoManager;
    private readonly ISmpBusinessCardManager _businessCardManager;
    private readonly ILogger<ServiceGroupController> _logger;

    public ServiceGroupController(
        ISmpServiceGroupManager serviceGroupManager,
        ISmpServiceInformationManager serviceInfoManager,
        ISmpBusinessCardManager businessCardManager,
        ILogger<ServiceGroupController> logger)
    {
        _serviceGroupManager = serviceGroupManager;
        _serviceInfoManager = serviceInfoManager;
        _businessCardManager = businessCardManager;
        _logger = logger;
    }

    /// <summary>
    /// Get a service group by participant identifier
    /// </summary>
    [HttpGet("{serviceGroupId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetServiceGroup(string serviceGroupId)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var serviceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);

            if (serviceGroup == null)
            {
                return NotFound(new { Error = "Service group not found" });
            }

            var documentTypes = await _serviceInfoManager.GetDocumentTypesAsync(participantId);

            var response = new ServiceGroupDto
            {
                ParticipantIdentifierScheme = participantId.Scheme,
                ParticipantIdentifierValue = participantId.Value,
                Extension = serviceGroup.Extension,
                ServiceMetadataReferences = documentTypes.Select(dt => new ServiceMetadataReferenceDto
                {
                    Href = $"{Request.Scheme}://{Request.Host}/{serviceGroupId}/services/{dt.ToUriEncoded()}",
                    DocumentTypeIdentifier = dt.ToString()
                }).ToList()
            };

            return Ok(response);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid participant identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get complete service group with all service metadata
    /// </summary>
    [HttpGet("complete/{serviceGroupId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCompleteServiceGroup(string serviceGroupId)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var serviceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);

            if (serviceGroup == null)
            {
                return NotFound(new { Error = "Service group not found" });
            }

            var serviceInfos = await _serviceInfoManager.GetByParticipantIdAsync(participantId);

            var response = new CompleteServiceGroupDto
            {
                ParticipantIdentifierScheme = participantId.Scheme,
                ParticipantIdentifierValue = participantId.Value,
                Extension = serviceGroup.Extension,
                ServiceMetadata = serviceInfos.Select(si => new ServiceMetadataDto
                {
                    ParticipantIdentifier = new IdentifierDto
                    {
                        Scheme = si.ParticipantIdentifier.Scheme,
                        Value = si.ParticipantIdentifier.Value
                    },
                    DocumentTypeIdentifier = new IdentifierDto
                    {
                        Scheme = si.DocumentTypeIdentifier.Scheme,
                        Value = si.DocumentTypeIdentifier.Value
                    },
                    Extension = si.Extension,
                    Processes = si.Processes.Select(p => new ProcessDto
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
                }).ToList()
            };

            return Ok(response);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid participant identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// Create or update a service group
    /// </summary>
    [HttpPut("{serviceGroupId}")]
    [Authorize]
    public async Task<IActionResult> CreateOrUpdateServiceGroup(string serviceGroupId, [FromBody] ServiceGroupDto request)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

            var existingServiceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);

            // Check ownership for existing service groups
            if (existingServiceGroup != null && existingServiceGroup.OwnerId != userId && !User.IsInRole("admin"))
            {
                return Forbid();
            }

            var serviceGroup = new SmpServiceGroup(participantId, existingServiceGroup?.OwnerId ?? userId)
            {
                Extension = request.Extension
            };

            await _serviceGroupManager.CreateOrUpdateAsync(serviceGroup);

            _logger.LogInformation("Service group {ServiceGroupId} created/updated by {UserId}", serviceGroupId, userId);

            return Ok(new
            {
                ParticipantIdentifierScheme = participantId.Scheme,
                ParticipantIdentifierValue = participantId.Value,
                OwnerId = serviceGroup.OwnerId
            });
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid participant identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// Delete a service group and all associated data
    /// </summary>
    [HttpDelete("{serviceGroupId}")]
    [Authorize]
    public async Task<IActionResult> DeleteServiceGroup(string serviceGroupId)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

            var existingServiceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);
            if (existingServiceGroup == null)
            {
                return NotFound(new { Error = "Service group not found" });
            }

            // Check ownership
            if (existingServiceGroup.OwnerId != userId && !User.IsInRole("admin"))
            {
                return Forbid();
            }

            // Delete all associated data
            await _serviceInfoManager.DeleteAllForParticipantAsync(participantId);
            await _businessCardManager.DeleteAsync(participantId);
            await _serviceGroupManager.DeleteAsync(participantId);

            _logger.LogInformation("Service group {ServiceGroupId} deleted by {UserId}", serviceGroupId, userId);

            return NoContent();
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid participant identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// List all service groups
    /// </summary>
    [HttpGet("list")]
    [AllowAnonymous]
    public async Task<IActionResult> ListServiceGroups()
    {
        var serviceGroups = await _serviceGroupManager.GetAllAsync();

        var response = serviceGroups.Select(sg => new
        {
            ParticipantIdentifierScheme = sg.ParticipantIdentifier.Scheme,
            ParticipantIdentifierValue = sg.ParticipantIdentifier.Value,
            sg.OwnerId,
            sg.CreatedAt,
            sg.ModifiedAt
        });

        return Ok(response);
    }
}
