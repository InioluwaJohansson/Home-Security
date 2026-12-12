using Home_Security.Interfaces.Services;
using System.Net;

namespace Home_Security.Middleware;

public class CountryFilterMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IGeoLocationService _geoIPService;
    private readonly IConfiguration _configuration;

    public CountryFilterMiddleware(
        RequestDelegate next,
        IGeoLocationService geoIPService,
        IConfiguration configuration)
    {
        _next = next;
        _geoIPService = geoIPService;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress;

        if (ipAddress == null ||
            IPAddress.IsLoopback(ipAddress) ||
            ipAddress.Equals(IPAddress.IPv6Any))
        {
            await context.Response.WriteAsync("Access denied.");
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        var countryCode = _geoIPService.GetCountryCode(ipAddress);

        var allowedCountries = _configuration
            .GetSection("GeoIP:AllowedCountries")
            .Get<string[]>() ?? [];

        if (countryCode == null ||
            !allowedCountries.Contains(countryCode, StringComparer.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Access denied from your location.");
            return;
        }

        context.Items["CountryCode"] = countryCode;

        await _next(context);
    }
}