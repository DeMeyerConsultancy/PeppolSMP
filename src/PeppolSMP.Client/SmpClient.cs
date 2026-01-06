using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace PeppolSMP.Client;

/// <summary>
/// Client for interacting with the Peppol SMP API
/// </summary>
public class SmpClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public SmpClient(string baseUrl, string? username = null, string? password = null)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/")
        };

        if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
        {
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        }

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    /// <summary>
    /// Sets Basic Auth credentials
    /// </summary>
    public void SetBasicAuth(string username, string password)
    {
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
    }

    /// <summary>
    /// Sets Bearer token authentication
    /// </summary>
    public void SetBearerToken(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    #region Status API

    /// <summary>
    /// Gets the server status
    /// </summary>
    public async Task<JsonElement> GetStatusAsync()
    {
        var response = await _httpClient.GetAsync("status");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Performs a health check
    /// </summary>
    public async Task<bool> HealthCheckAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("status/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    #endregion

    #region Service Group API

    /// <summary>
    /// Lists all service groups
    /// </summary>
    public async Task<JsonElement> ListServiceGroupsAsync()
    {
        var response = await _httpClient.GetAsync("list");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Gets a service group by participant identifier
    /// </summary>
    public async Task<JsonElement?> GetServiceGroupAsync(string participantId)
    {
        var encodedId = Uri.EscapeDataString(participantId);
        var response = await _httpClient.GetAsync(encodedId);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Gets a complete service group with all metadata
    /// </summary>
    public async Task<JsonElement?> GetCompleteServiceGroupAsync(string participantId)
    {
        var encodedId = Uri.EscapeDataString(participantId);
        var response = await _httpClient.GetAsync($"complete/{encodedId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Creates or updates a service group
    /// </summary>
    public async Task<JsonElement> CreateServiceGroupAsync(string participantId, object serviceGroup)
    {
        var encodedId = Uri.EscapeDataString(participantId);
        var response = await _httpClient.PutAsJsonAsync(encodedId, serviceGroup, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Deletes a service group
    /// </summary>
    public async Task<bool> DeleteServiceGroupAsync(string participantId)
    {
        var encodedId = Uri.EscapeDataString(participantId);
        var response = await _httpClient.DeleteAsync(encodedId);
        return response.IsSuccessStatusCode;
    }

    #endregion

    #region Service Metadata API

    /// <summary>
    /// Gets service metadata for a document type
    /// </summary>
    public async Task<JsonElement?> GetServiceMetadataAsync(string participantId, string documentTypeId)
    {
        var encodedParticipantId = Uri.EscapeDataString(participantId);
        var encodedDocTypeId = Uri.EscapeDataString(documentTypeId);
        var response = await _httpClient.GetAsync($"{encodedParticipantId}/services/{encodedDocTypeId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Creates or updates service metadata
    /// </summary>
    public async Task<JsonElement> CreateServiceMetadataAsync(string participantId, string documentTypeId, object serviceMetadata)
    {
        var encodedParticipantId = Uri.EscapeDataString(participantId);
        var encodedDocTypeId = Uri.EscapeDataString(documentTypeId);
        var response = await _httpClient.PutAsJsonAsync($"{encodedParticipantId}/services/{encodedDocTypeId}", serviceMetadata, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Deletes service metadata
    /// </summary>
    public async Task<bool> DeleteServiceMetadataAsync(string participantId, string documentTypeId)
    {
        var encodedParticipantId = Uri.EscapeDataString(participantId);
        var encodedDocTypeId = Uri.EscapeDataString(documentTypeId);
        var response = await _httpClient.DeleteAsync($"{encodedParticipantId}/services/{encodedDocTypeId}");
        return response.IsSuccessStatusCode;
    }

    #endregion

    #region Business Card API

    /// <summary>
    /// Lists all business cards
    /// </summary>
    public async Task<JsonElement> ListBusinessCardsAsync()
    {
        var response = await _httpClient.GetAsync("businesscard");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Gets a business card
    /// </summary>
    public async Task<JsonElement?> GetBusinessCardAsync(string participantId)
    {
        var encodedId = Uri.EscapeDataString(participantId);
        var response = await _httpClient.GetAsync($"businesscard/{encodedId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Creates or updates a business card
    /// </summary>
    public async Task<JsonElement> CreateBusinessCardAsync(string participantId, object businessCard)
    {
        var encodedId = Uri.EscapeDataString(participantId);
        var response = await _httpClient.PutAsJsonAsync($"businesscard/{encodedId}", businessCard, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
    }

    /// <summary>
    /// Deletes a business card
    /// </summary>
    public async Task<bool> DeleteBusinessCardAsync(string participantId)
    {
        var encodedId = Uri.EscapeDataString(participantId);
        var response = await _httpClient.DeleteAsync($"businesscard/{encodedId}");
        return response.IsSuccessStatusCode;
    }

    #endregion

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
