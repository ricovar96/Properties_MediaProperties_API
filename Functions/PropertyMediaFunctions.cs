using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Properties_MediaProperties_API.Services;

namespace Properties_MediaProperties_API.Functions;

public sealed class PropertyMediaFunctions
{
    private readonly PropertyService _propertyService;
    private readonly ApiKeyAuthService _authService;

    public PropertyMediaFunctions(PropertyService propertyService, ApiKeyAuthService authService)
    {
        _propertyService = propertyService;
        _authService = authService;
    }

    [Function("GetPropertyMedia")]
    public async Task<IActionResult> GetPropertyMedia(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "propertymedia")] HttpRequest req)
    {
        if (!_authService.IsAuthorized(req)) return new UnauthorizedResult();

        var result = await _propertyService.GetPropertyMediaAsync(
            listingKey: GetString(req, "listingKey"),
            page: GetInt(req, "page") ?? 1,
            pageSize: GetInt(req, "pageSize") ?? 10);

        return new OkObjectResult(result);
    }

    [Function("GetPropertyMediaByListingKey")]
    public async Task<IActionResult> GetPropertyMediaByListingKey(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "properties/{listingKey}/media")] HttpRequest req,
        string listingKey)
    {
        if (!_authService.IsAuthorized(req)) return new UnauthorizedResult();

        var result = await _propertyService.GetPropertyMediaAsync(
            listingKey: listingKey,
            page: GetInt(req, "page") ?? 1,
            pageSize: GetInt(req, "pageSize") ?? 100);

        return new OkObjectResult(result);
    }

    private static string? GetString(HttpRequest req, string key) => req.Query.TryGetValue(key, out var value) ? value.ToString() : null;
    private static int? GetInt(HttpRequest req, string key) => int.TryParse(GetString(req, key), out var value) ? value : null;
}
