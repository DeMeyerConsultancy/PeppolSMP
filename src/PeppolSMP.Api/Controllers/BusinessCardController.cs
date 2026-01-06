using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeppolSMP.Api.DTOs;
using PeppolSMP.Core.Domain.BusinessCard;
using PeppolSMP.Core.Domain.Identifiers;
using PeppolSMP.Core.Storage;

namespace PeppolSMP.Api.Controllers;

/// <summary>
/// API controller for managing Business Cards
/// </summary>
[ApiController]
[Route("businesscard")]
public class BusinessCardController : ControllerBase
{
    private readonly ISmpServiceGroupManager _serviceGroupManager;
    private readonly ISmpBusinessCardManager _businessCardManager;
    private readonly ILogger<BusinessCardController> _logger;

    public BusinessCardController(
        ISmpServiceGroupManager serviceGroupManager,
        ISmpBusinessCardManager businessCardManager,
        ILogger<BusinessCardController> logger)
    {
        _serviceGroupManager = serviceGroupManager;
        _businessCardManager = businessCardManager;
        _logger = logger;
    }

    /// <summary>
    /// Get a business card by participant identifier
    /// </summary>
    [HttpGet("{serviceGroupId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBusinessCard(string serviceGroupId)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);

            var serviceGroup = await _serviceGroupManager.GetByParticipantIdAsync(participantId);
            if (serviceGroup == null)
            {
                return NotFound(new { Error = "Service group not found" });
            }

            var businessCard = await _businessCardManager.GetByParticipantIdAsync(participantId);
            if (businessCard == null)
            {
                return NotFound(new { Error = "Business card not found" });
            }

            var response = MapToDto(businessCard);
            return Ok(response);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid participant identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// Create or update a business card
    /// </summary>
    [HttpPut("{serviceGroupId}")]
    [Authorize]
    public async Task<IActionResult> CreateOrUpdateBusinessCard(
        string serviceGroupId,
        [FromBody] BusinessCardDto request)
    {
        try
        {
            var participantId = ParticipantIdentifier.Parse(serviceGroupId);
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

            var businessCard = new SmpBusinessCard(participantId)
            {
                Entities = request.Entities.Select(e => new SmpBusinessCardEntity
                {
                    Id = e.Id ?? Guid.NewGuid().ToString(),
                    Names = e.Names.Select(n => new SmpBusinessCardName
                    {
                        Name = n.Name,
                        LanguageCode = n.LanguageCode
                    }).ToList(),
                    CountryCode = e.CountryCode,
                    GeographicalInformation = e.GeographicalInformation,
                    Identifiers = e.Identifiers.Select(i => new SmpBusinessCardIdentifier
                    {
                        Scheme = i.Scheme,
                        Value = i.Value
                    }).ToList(),
                    WebsiteUrls = e.WebsiteUrls,
                    Contacts = e.Contacts.Select(c => new SmpBusinessCardContact
                    {
                        Type = c.Type,
                        Name = c.Name,
                        PhoneNumber = c.PhoneNumber,
                        Email = c.Email
                    }).ToList(),
                    AdditionalInformation = e.AdditionalInformation,
                    RegistrationDate = string.IsNullOrEmpty(e.RegistrationDate)
                        ? null
                        : DateOnly.Parse(e.RegistrationDate)
                }).ToList()
            };

            await _businessCardManager.CreateOrUpdateAsync(businessCard);

            _logger.LogInformation(
                "Business card {ServiceGroupId} created/updated by {UserId}",
                serviceGroupId, userId);

            return Ok(MapToDto(businessCard));
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid identifier or date format: {ex.Message}" });
        }
    }

    /// <summary>
    /// Delete a business card
    /// </summary>
    [HttpDelete("{serviceGroupId}")]
    [Authorize]
    public async Task<IActionResult> DeleteBusinessCard(string serviceGroupId)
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

            var deleted = await _businessCardManager.DeleteAsync(participantId);
            if (!deleted)
            {
                return NotFound(new { Error = "Business card not found" });
            }

            _logger.LogInformation(
                "Business card {ServiceGroupId} deleted by {UserId}",
                serviceGroupId, userId);

            return NoContent();
        }
        catch (FormatException ex)
        {
            return BadRequest(new { Error = $"Invalid participant identifier: {ex.Message}" });
        }
    }

    /// <summary>
    /// List all business cards
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ListBusinessCards()
    {
        var businessCards = await _businessCardManager.GetAllAsync();
        var response = businessCards.Select(MapToDto);
        return Ok(response);
    }

    private static BusinessCardDto MapToDto(SmpBusinessCard businessCard)
    {
        return new BusinessCardDto
        {
            ParticipantIdentifier = new IdentifierDto
            {
                Scheme = businessCard.ParticipantIdentifier.Scheme,
                Value = businessCard.ParticipantIdentifier.Value
            },
            Entities = businessCard.Entities.Select(e => new BusinessCardEntityDto
            {
                Id = e.Id,
                Names = e.Names.Select(n => new BusinessCardNameDto
                {
                    Name = n.Name,
                    LanguageCode = n.LanguageCode
                }).ToList(),
                CountryCode = e.CountryCode,
                GeographicalInformation = e.GeographicalInformation,
                Identifiers = e.Identifiers.Select(i => new BusinessCardIdentifierDto
                {
                    Scheme = i.Scheme,
                    Value = i.Value
                }).ToList(),
                WebsiteUrls = e.WebsiteUrls,
                Contacts = e.Contacts.Select(c => new BusinessCardContactDto
                {
                    Type = c.Type,
                    Name = c.Name,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email
                }).ToList(),
                AdditionalInformation = e.AdditionalInformation,
                RegistrationDate = e.RegistrationDate?.ToString("yyyy-MM-dd")
            }).ToList()
        };
    }
}
