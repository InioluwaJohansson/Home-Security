using MaxMind.GeoIP2;
using MaxMind.GeoIP2.Exceptions;
using System.Net;

public interface IGeoLocationService
{
    string? GetCountryCode(IPAddress ipAddress);
}