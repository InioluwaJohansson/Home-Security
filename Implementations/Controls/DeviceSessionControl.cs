using Home_Security.Entities.Identity;
using Home_Security.Interfaces.Controls;
using Home_Security.Interfaces.Services;
using Home_Security.Models.DTOs;
using Home_Security.Models.Enums;
namespace Home_Security.Implementations.Controls;

public class DeviceSessionControl : IDeviceSessionControl
{
    IAuthControl _authControl;
    IDeviceSessionService _deviceSessionService;
    public DeviceSessionControl(IAuthControl authControl, IDeviceSessionService deviceSessionService)
    {
        _authControl = authControl;
        _deviceSessionService = deviceSessionService;
    }
    public async Task<BaseResponse> AcceptDeviceSession(GetAuthControlInfoDto getAuthControlInfoDto, string sessionId)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false)
        {
            var deviceSession = await _deviceSessionService.AcceptDeviceSession(sessionId, auth.Id);
            return deviceSession;
        }
        return _authControl.AuthFaliure();
    }
    public async Task<BaseResponse> RevokeDeviceSession(GetAuthControlInfoDto getAuthControlInfoDto, string sessionId)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false)
        {
            var deviceSession = await _deviceSessionService.RevokeDeviceSession(sessionId, auth.Id);
            return deviceSession;
        }
        return _authControl.AuthFaliure();
    }
    public async Task<DeviceSessionsResponseModel> GetDeviceSessionByPerson(GetAuthControlInfoDto getAuthControlInfoDto)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false && auth.Role == Role.Owner)
        {
            var deviceSession = await _deviceSessionService.GetDeviceSessionByPerson(auth.Id);
            return deviceSession;

        }
        return new DeviceSessionsResponseModel()
        {
            Data = null,
            Status = _authControl.AuthFaliure().Status,
            Message = _authControl.AuthFaliure().Message
        };
    }
    public async Task<DeviceSessionsResponseModel> GetAllDeviceSessions(GetAuthControlInfoDto getAuthControlInfoDto)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false && auth.Role == Role.Owner)
        {
            var deviceSession = await _deviceSessionService.GetAllDeviceSessions();
            return deviceSession;
        }
        return new DeviceSessionsResponseModel()
        {
            Data = null,
            Status = _authControl.AuthFaliure().Status,
            Message = _authControl.AuthFaliure().Message
        };
    }
}