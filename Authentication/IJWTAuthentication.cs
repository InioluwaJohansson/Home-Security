using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using Home_Security.Entities;
using Home_Security.Models.DTOs;
namespace Home_Security.Authentication;

public interface IJWTAuthentication
{
    public Task <string> GenerateToken(GetUserDto getUserDto, HttpRequest token);
    public GetUserDto? GetUserFromToken(string token);
    public Task<GetUserDto?> GetUserFromToken(HttpRequest token);
    public string AssignBrowserId(HttpRequest token);
    public string GenerateHardwareToken(GetHardwareDataDto getHardwareDataDto);
    public GetHardwareDataDto? ValidateHardwareToken(string token);
    public Task RefreshBrowserId(CancellationToken cancellationToken);
}
