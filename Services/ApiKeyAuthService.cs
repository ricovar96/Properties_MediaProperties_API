using Microsoft.AspNetCore.Http;

namespace Properties_MediaProperties_API.Services;

public sealed class ApiKeyAuthService
{
    private readonly string? _apiKey = Environment.GetEnvironmentVariable("APIKEY");

    public bool IsAuthorized(HttpRequest request)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            return false;

        if (!request.Headers.TryGetValue("APIKEY", out var providedKey))
            return false;

        return string.Equals(providedKey.ToString(), _apiKey, StringComparison.Ordinal);
    }
}
