using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeppolSMP.Core.Storage;

namespace PeppolSMP.Api.Controllers;

/// <summary>
/// API controller for server status and health checks
/// </summary>
[ApiController]
[Route("status")]
public class StatusController : ControllerBase
{
    private readonly ISmpServiceGroupManager _serviceGroupManager;
    private readonly ISmpServiceInformationManager _serviceInfoManager;
    private readonly ISmpBusinessCardManager _businessCardManager;

    public StatusController(
        ISmpServiceGroupManager serviceGroupManager,
        ISmpServiceInformationManager serviceInfoManager,
        ISmpBusinessCardManager businessCardManager)
    {
        _serviceGroupManager = serviceGroupManager;
        _serviceInfoManager = serviceInfoManager;
        _businessCardManager = businessCardManager;
    }

    /// <summary>
    /// Get server status
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetStatus()
    {
        var serviceGroups = await _serviceGroupManager.GetAllAsync();
        var businessCards = await _businessCardManager.GetAllAsync();

        var totalEndpoints = 0;
        foreach (var sg in serviceGroups)
        {
            var serviceInfos = await _serviceInfoManager.GetByParticipantIdAsync(sg.ParticipantIdentifier);
            totalEndpoints += serviceInfos.Sum(si => si.TotalEndpointCount);
        }

        return Ok(new
        {
            Status = "OK",
            Version = "1.0.0",
            ServerTime = DateTime.UtcNow,
            Statistics = new
            {
                ServiceGroupCount = serviceGroups.Count,
                BusinessCardCount = businessCards.Count,
                TotalEndpoints = totalEndpoints
            }
        });
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { Status = "Healthy" });
    }
}
