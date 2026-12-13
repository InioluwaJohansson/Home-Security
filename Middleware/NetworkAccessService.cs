using System.Net;

namespace Home_Security.Middleware;

public class NetworkAccessService : INetworkAccessService
{
    private readonly IPNetwork[] _trustedNetworks;
    public NetworkAccessService(IConfiguration configuration)
    {
        _trustedNetworks = configuration.GetSection("GeoIP:TrustedNetworks").Get<string[]>()?.Select(IPNetwork.Parse).ToArray() ?? [];
    }
    public bool IsTrustedLocalNetwork(IPAddress ipAddress)
    {
        if (ipAddress.IsIPv4MappedToIPv6) ipAddress = ipAddress.MapToIPv4();
        return _trustedNetworks.Any(network => network.Contains(ipAddress));
    }
}