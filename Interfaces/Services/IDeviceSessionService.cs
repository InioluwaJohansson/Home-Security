using System.Linq.Expressions;
using Home_Security.Entities;
using Home_Security.Models.DTOs;

namespace Home_Security.Interfaces.Services;

public interface IDeviceSessionService
{
    public Task<GetDeviceSessionDto> AddSession(CreateDeviceSessionDto createDeviceSessionDto);
    public Task<BaseResponse> UpdateSession(UpdateDeviceSessionDto updateDeviceSessionDto, int personId);
    public Task<BaseResponse> AcceptDeviceSession(string sessionId, int personId);
    public Task<BaseResponse> RevokeDeviceSession(string deviceSessionId, string browserId, int personId);
    public Task<GetDeviceSessionDto> GetDeviceSession(Expression<Func<DeviceSession, bool>> expression);
    public Task<DeviceSessionsResponseModel> GetDeviceSessionByPerson(int personId);
    public Task<DeviceSessionsResponseModel> GetAllDeviceSessions();
}