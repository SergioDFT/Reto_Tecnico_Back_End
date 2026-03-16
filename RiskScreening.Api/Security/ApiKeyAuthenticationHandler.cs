using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RiskScreening.Infrastructure.Data.Context;

namespace RiskScreening.Api.Security;

public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    private readonly RiskScreeningDbContext _db;
    private const string HeaderName = "X-Api-Key";

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        RiskScreeningDbContext db)
        : base(options, logger, encoder)
    {
        _db = db;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(HeaderName, out var apiKeyValues))
            return AuthenticateResult.Fail("API Key missing.");

        var apiKey = apiKeyValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(apiKey))
            return AuthenticateResult.Fail("API Key empty.");

        var client = await _db.ApiClients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ApiKey == apiKey && x.IsActive);

        if (client is null)
            return AuthenticateResult.Fail("Invalid API Key.");

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, client.ClientName),
            new Claim(ClaimTypes.NameIdentifier, client.Id.ToString())
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}