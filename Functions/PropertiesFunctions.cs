using System.Drawing.Printing;
using System.Drawing;
using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Properties_MediaProperties_API.Services;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Policy;

namespace Properties_MediaProperties_API.Functions;

public sealed class PropertiesFunctions
{
    private readonly PropertyService _propertyService;
    private readonly ApiKeyAuthService _authService;

    public PropertiesFunctions(PropertyService propertyService, ApiKeyAuthService authService)
    {
        _propertyService = propertyService;
        _authService = authService;
    }

    [Function("GetProperties")]
    public async Task<IActionResult> GetProperties(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "properties")] HttpRequest req)
    {
        if (!_authService.IsAuthorized(req))
            return new UnauthorizedResult();

        var result = await _propertyService.SearchPropertiesAsync(
            status: GetString(req, "status"),
            city: GetString(req, "city"),
            propertyType: GetString(req, "propertyType"),
            propertySubType: GetString(req, "propertySubType"),
            minPrice: GetDecimal(req, "minPrice"),
            maxPrice: GetDecimal(req, "maxPrice"),
            beds: GetInt(req, "beds"),
            baths: GetDecimal(req, "baths"),
            page: GetInt(req, "page") ?? 1,
            pageSize: GetInt(req, "pageSize") ?? 10);

        return new OkObjectResult(result);
    }

    [Function("GetPropertyByListingKey")]
    public async Task<IActionResult> GetPropertyByListingKey(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "properties/{listingKey}")] HttpRequest req,
        string listingKey)
    {
        if (!_authService.IsAuthorized(req))
            return new UnauthorizedResult();

        var property = await _propertyService.GetPropertyByListingKeyAsync(listingKey);

        if (property is null)
            return new NotFoundResult();

        return new OkObjectResult(property);
    }

    [Function("SharedProperty")]
    public async Task<IActionResult> SharedProperty(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "shared/property/{listingKey}")] HttpRequest req,
        string listingKey)
    {
        var property = await _propertyService.GetPropertyByListingKeyAsync(listingKey);

        const string siteUrl = "https://ricosrealtors.com";
        const string defaultImageUrl = "https://ricosrealtors.com/los-ricos-logo.png";

        if (property is null)
        {
            var fallbackHtml = BuildSharedPropertyHtml(
                title: "Los Ricos Realtors — Abriendo puertas en Florida Central",
                description: "Explora propiedades en venta y alquiler en Orlando, Kissimmee y Florida Central.",
                imageUrl: defaultImageUrl,
                redirectUrl: $"{siteUrl}/propiedades"
            );

            return new ContentResult
            {
                Content = fallbackHtml,
                ContentType = "text/html; charset=utf-8",
                StatusCode = StatusCodes.Status200OK
            };
        }

        var price = property.ListPrice.HasValue
            ? property.ListPrice.Value.ToString("C0", CultureInfo.GetCultureInfo("en-US"))
            : "Precio disponible bajo solicitud";

        var address = !string.IsNullOrWhiteSpace(property.UnparsedAddress)
            ? property.UnparsedAddress
            : "Propiedad en Florida Central";

        var cityStateZip = $"{property.City}, {property.StateOrProvince} {property.PostalCode}".Trim();

        var title = $"{price} - {address}";

        var description = !string.IsNullOrWhiteSpace(property.PropertyType)
            ? $"{property.PropertyType} en {cityStateZip}. Ver detalles en Los Ricos Realtors."
            : $"Propiedad en {cityStateZip}. Ver detalles en Los Ricos Realtors.";

        var imageUrl = !string.IsNullOrWhiteSpace(property.PrimaryPhotoUrl)
            ? property.PrimaryPhotoUrl
            : defaultImageUrl;

        var frontendListingKey = !string.IsNullOrWhiteSpace(property.ListingKey)
            ? property.ListingKey
            : listingKey;

        var redirectUrl = $"{siteUrl}/propiedades/{WebUtility.UrlEncode(frontendListingKey)}";

        var html = BuildSharedPropertyHtml(
            title: title,
            description: description,
            imageUrl: imageUrl,
            redirectUrl: redirectUrl
        );

        return new ContentResult
        {
            Content = html,
            ContentType = "text/html; charset=utf-8",
            StatusCode = StatusCodes.Status200OK
        };
    }

    private static string BuildSharedPropertyHtml(
        string title,
        string description,
        string imageUrl,
        string redirectUrl)
    {
        static string E(string value) => WebUtility.HtmlEncode(value ?? string.Empty);

        var html = """
    <!doctype html>
    <html lang="es">
      <head>
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1" />

        <title>{{TITLE}}</title>
        <meta name="description" content="{{DESCRIPTION}}" />

        <meta property="og:type" content="website" />
        <meta property="og:locale" content="es_US" />
        <meta property="og:site_name" content="Los Ricos Realtors" />
        <meta property="og:title" content="{{TITLE}}" />
        <meta property="og:description" content="{{DESCRIPTION}}" />
        <meta property="og:image" content="{{IMAGE_URL}}" />
        <meta property="og:image:secure_url" content="{{IMAGE_URL}}" />
        <meta property="og:url" content="{{REDIRECT_URL}}" />

        <meta name="twitter:card" content="summary_large_image" />
        <meta name="twitter:title" content="{{TITLE}}" />
        <meta name="twitter:description" content="{{DESCRIPTION}}" />
        <meta name="twitter:image" content="{{IMAGE_URL}}" />

        <meta http-equiv="refresh" content="1;url={{REDIRECT_URL}}" />

        <style>
          body {
            margin: 0;
            font-family: Arial, sans-serif;
            background: #f8fafc;
            color: #0f172a;
            display: flex;
            min-height: 100vh;
            align-items: center;
            justify-content: center;
            text-align: center;
            padding: 24px;
          }

          .card {
            max-width: 480px;
            background: white;
            border-radius: 18px;
            padding: 24px;
            box-shadow: 0 10px 35px rgba(15, 23, 42, 0.12);
          }

          img {
            width: 100%;
            max-height: 260px;
            object-fit: cover;
            border-radius: 14px;
            margin-bottom: 16px;
          }

          h1 {
            font-size: 22px;
            margin: 0 0 10px;
            color: #123b6d;
          }

          p {
            font-size: 15px;
            line-height: 1.6;
            color: #475569;
          }

          a {
            display: inline-block;
            margin-top: 12px;
            background: #123b6d;
            color: white;
            text-decoration: none;
            padding: 12px 18px;
            border-radius: 10px;
            font-weight: bold;
          }
        </style>
      </head>

      <body>
        <div class="card">
          <img src="{{IMAGE_URL}}" alt="{{TITLE}}" />
          <h1>{{TITLE}}</h1>
          <p>{{DESCRIPTION}}</p>
          <a href="{{REDIRECT_URL}}">Ver propiedad</a>
        </div>

        <script>
          setTimeout(function () {
            window.location.href = "{{REDIRECT_URL}}";
          }, 800);
        </script>
      </body>
    </html>
    """;

        return html
            .Replace("{{TITLE}}", E(title))
            .Replace("{{DESCRIPTION}}", E(description))
            .Replace("{{IMAGE_URL}}", E(imageUrl))
            .Replace("{{REDIRECT_URL}}", E(redirectUrl));
    }

    private static string? GetString(HttpRequest req, string key)
    {
        return req.Query.TryGetValue(key, out var value)
            ? value.ToString()
            : null;
    }

    private static int? GetInt(HttpRequest req, string key)
    {
        return int.TryParse(GetString(req, key), out var value)
            ? value
            : null;
    }

    private static decimal? GetDecimal(HttpRequest req, string key)
    {
        return decimal.TryParse(GetString(req, key), out var value)
            ? value
            : null;
    }
}