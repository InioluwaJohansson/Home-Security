using MaxMind.GeoIP2;
using MaxMind.GeoIP2.Exceptions;
using System.Net;

public class GeoLocationService : IGeoLocationService, IDisposable
{
    private readonly DatabaseReader _reader;

    public GeoLocationService(IWebHostEnvironment environment)
    {
        var databasePath = Path.Combine(
            environment.ContentRootPath,
            "storage",
            "GeoIP",
            "GeoLite2-Country.mmdb"
        );

        _reader = new DatabaseReader(databasePath);
    }

    public string? GetCountryCode(IPAddress ipAddress)
    {
        if (ipAddress.IsIPv4MappedToIPv6)
            ipAddress = ipAddress.MapToIPv4();

        try
        {
            return _reader.Country(ipAddress).Country.IsoCode;
        }
        catch (AddressNotFoundException)
        {
            return null;
        }
    }

    public void Dispose()
    {
        _reader.Dispose();
    }
}