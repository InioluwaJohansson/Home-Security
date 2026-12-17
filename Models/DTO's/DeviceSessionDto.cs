using Home_Security.Models.Enums;
namespace Home_Security.Models.DTOs;

public class CreateDeviceSessionDto
{
    public string SessionId { get; set; } = null!;
    public string BrowserId { get; set; } = null!;
    public int PersonId { get; set; }
    public string? DeviceName { get; set; }
    public string? BrowserName { get; set; }
    public string? BrowserVersion { get; set; }
    public string? OperatingSystem { get; set; }
    public string? DeviceType { get; set; }
    public string? DeviceModel { get; set; }
    public string? IPAddress { get; set; }
    public string? CountryCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastSeen { get; set; }
    public DateTime? RevokedAt { get; set; }
    public bool IsRevoked { get; set; }
    public bool IsTrusted { get; set; }
}
public class UpdateDeviceSessionDto
{
    public int Id { get; set; }
    public string SessionId { get; set; } = null!;
    public string BrowserId { get; set; } = null!;
    public int PersonId { get; set; }
    public string? DeviceName { get; set; }
    public string? BrowserName { get; set; }
    public string? BrowserVersion { get; set; }
    public string? OperatingSystem { get; set; }
    public string? DeviceType { get; set; }
    public string? DeviceModel { get; set; }
    public string? IPAddress { get; set; }
    public string? CountryCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastSeen { get; set; }
    public DateTime? RevokedAt { get; set; }
    public bool IsRevoked { get; set; }
    public bool IsTrusted { get; set; }
}
public class GetDeviceSessionDto
{
    public int Id { get; set; }
    public string SessionId { get; set; } = null!;
    public string BrowserId { get; set; } = null!;
    public int PersonId { get; set; }
    public string? DeviceName { get; set; }
    public string? BrowserName { get; set; }
    public string? BrowserVersion { get; set; }
    public string? OperatingSystem { get; set; }
    public string? DeviceType { get; set; }
    public string? DeviceModel { get; set; }
    public string? IPAddress { get; set; }
    public string? CountryCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastSeen { get; set; }
    public DateTime? RevokedAt { get; set; }
    public bool IsRevoked { get; set; }
    public bool IsTrusted { get; set; }
}
public class DeviceSessionResponseModel : BaseResponse
{
    public GetDeviceSessionDto Data { get; set; }
}
public class DeviceSessionsResponseModel : BaseResponse
{
    public ICollection<GetDeviceSessionDto> Data { get; set; } = new HashSet<GetDeviceSessionDto>();
}
