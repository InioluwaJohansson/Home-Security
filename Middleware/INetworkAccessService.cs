using System.Net;

namespace Home_Security.Middleware;

public interface INetworkAccessService
{
    bool IsTrustedLocalNetwork(IPAddress ipAddress);
}