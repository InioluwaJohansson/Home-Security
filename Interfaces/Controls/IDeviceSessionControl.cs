using System.Linq.Expressions;
using Home_Security.Entities;
using Home_Security.Models.DTOs;
namespace Home_Security.Interfaces.Controls;
public interface IDeviceSessionControl
{
    public Task<BaseResponse> AcceptDeviceSession(GetAuthControlInfoDto getAuthControlInfoDto, string sessionId);
    public Task<BaseResponse> RevokeDeviceSession(GetAuthControlInfoDto getAuthControlInfoDto, string sessionId);
    public Task<DeviceSessionsResponseModel> GetDeviceSessionByPerson(GetAuthControlInfoDto getAuthControlInfoDto);
    public Task<DeviceSessionsResponseModel> GetAllDeviceSessions(GetAuthControlInfoDto getAuthControlInfoDto);
}