using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using PeppolSMP.Core.Storage;

namespace PeppolSMP.Api.Authentication;

/// <summary>
/// Authentication handler that supports both Basic Auth and Bearer Token
/// </summary>
public class SmpAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly ISmpUserManager _userManager;

    public SmpAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISmpUserManager userManager)
        : base(options, logger, encoder)
    {
        _userManager = userManager;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
        {
            return AuthenticateResult.NoResult();
        }

        var authHeader = Request.Headers.Authorization.ToString();

        // Try Bearer Token first
        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader["Bearer ".Length..].Trim();
            return await ValidateBearerTokenAsync(token);
        }

        // Try Basic Auth
        if (authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            var encodedCredentials = authHeader["Basic ".Length..].Trim();
            return await ValidateBasicAuthAsync(encodedCredentials);
        }

        return AuthenticateResult.NoResult();
    }

    private async Task<AuthenticateResult> ValidateBearerTokenAsync(string token)
    {
        // Simple token validation - in production, use JWT or similar
        // Token format: username:password (base64 encoded)
        try
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var parts = decoded.Split(':', 2);
            if (parts.Length != 2)
            {
                return AuthenticateResult.Fail("Invalid token format");
            }

            return await ValidateCredentialsAsync(parts[0], parts[1]);
        }
        catch
        {
            return AuthenticateResult.Fail("Invalid token");
        }
    }

    private async Task<AuthenticateResult> ValidateBasicAuthAsync(string encodedCredentials)
    {
        try
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
            var parts = decoded.Split(':', 2);
            if (parts.Length != 2)
            {
                return AuthenticateResult.Fail("Invalid credentials format");
            }

            return await ValidateCredentialsAsync(parts[0], parts[1]);
        }
        catch
        {
            return AuthenticateResult.Fail("Invalid credentials");
        }
    }

    private async Task<AuthenticateResult> ValidateCredentialsAsync(string username, string password)
    {
        var user = await _userManager.ValidateCredentialsAsync(username, password);
        if (user == null)
        {
            return AuthenticateResult.Fail("Invalid username or password");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Basic realm=\"SMP\", Bearer";
        return base.HandleChallengeAsync(properties);
    }
}
