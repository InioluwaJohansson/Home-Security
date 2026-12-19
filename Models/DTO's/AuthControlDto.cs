using Home_Security.Entities.Identity;

namespace Home_Security.Models.DTOs;
public class GetAuthControlDto : BaseResponse
{
    public int Id { get; set; }
    public Role Role { get; set; }
    public bool IsDisabled { get; set; }
}
public class GetAuthControlInfoDto : GetDeviceSessionDto
{
    public string UserName { get; set; }
    public string RoleName { get; set; }
    public Role Role { get; set; }
    public string AuthorizationCode { get; set; }
}