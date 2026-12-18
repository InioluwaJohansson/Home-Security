using MaxMind.GeoIP2;
using MaxMind.GeoIP2.Exceptions;
using System.Net;
namespace Home_Security.Middleware;
public interface IGeoLocationService
{
    string? GetCountryCode(IPAddress ipAddress);
}