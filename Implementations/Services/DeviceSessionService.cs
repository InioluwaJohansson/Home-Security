using System.Collections.Generic;
using System.Linq.Expressions;
using Azure.Identity;
using Home_Security.Entities;
using Home_Security.Entities.Identity;
using Home_Security.Interfaces.Repositories;
using Home_Security.Interfaces.Services;
using Home_Security.Models.DTOs;
using Home_Security.Models.Enums;
using Home_Security.RealTimeServices;

namespace Home_Security.Implementations.Services;

public class DeviceSessionService : IDeviceSessionService
{
    IDeviceSessionRepo _deviceSessionRepo;
    IRealtimeNotificationService _realtimeNotificationService;
    public DeviceSessionService(IDeviceSessionRepo deviceSessionRepo, IRealtimeNotificationService realtimeNotificationService)
    {
        _deviceSessionRepo = deviceSessionRepo;
        _realtimeNotificationService = realtimeNotificationService;
    }
    public async Task<BaseResponse> AddSession(CreateDeviceSessionDto createDeviceSessionDto)
    {
        var getDeviceSession = (await _deviceSessionRepo.GetByExpression(x => x.PersonId == createDeviceSessionDto.PersonId)).Any();
        if (createDeviceSessionDto != null)
        {
            var deviceSession = new DeviceSession()
            {
                SessionId = createDeviceSessionDto.SessionId,
                BrowserId = createDeviceSessionDto.BrowserId,
                PersonId = createDeviceSessionDto.PersonId,
                DeviceName = createDeviceSessionDto.DeviceName,
                BrowserName = createDeviceSessionDto.BrowserName,
                BrowserVersion = createDeviceSessionDto.BrowserVersion,
                OperatingSystem = createDeviceSessionDto.OperatingSystem,
                DeviceType = createDeviceSessionDto.DeviceType,
                DeviceModel = createDeviceSessionDto.DeviceModel,
                IPAddress = createDeviceSessionDto.IPAddress,
                CountryCode = createDeviceSessionDto.CountryCode,
                CreatedAt = DateTime.UtcNow,
                LastSeen = DateTime.UtcNow,
                IsRevoked = false,
                IsTrusted = false,
                IsDeleted = false,
                CreatedBy = createDeviceSessionDto.PersonId,
                LastModifiedBy = createDeviceSessionDto.PersonId,
                LastModifiedOn = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };
            if(getDeviceSession == false) deviceSession.IsTrusted = true;
            deviceSession = await _deviceSessionRepo.Create(deviceSession);
            if(getDeviceSession == false) await _realtimeNotificationService.NotifyAll("DeviceSessionCreated", new List<Role> { Role.Owner }, GetDetails(deviceSession));
            else await _realtimeNotificationService.NotifyAll("VerifyDeviceSession", deviceSession.PersonId, GetDetails(deviceSession));
            return new BaseResponse()
            {
                Status = true,
                Message = "Device Session Added"
            };
        }
        return new BaseResponse()
        {
            Status = false,
            Message = "Unable to add Device Session"
        };
    }
    public async Task<BaseResponse> UpdateSession(UpdateDeviceSessionDto updateDeviceSessionDto, int personId)
    {
        var deviceSession = await _deviceSessionRepo.Get(x => x.Id == updateDeviceSessionDto.Id && x.IsRevoked == false);
        if (deviceSession != null)
        {
            deviceSession.SessionId = updateDeviceSessionDto.SessionId ?? deviceSession.SessionId;
            deviceSession.BrowserId = updateDeviceSessionDto.BrowserId ?? deviceSession.BrowserId;
            deviceSession.PersonId = updateDeviceSessionDto.PersonId;
            deviceSession.DeviceName = updateDeviceSessionDto.DeviceName ?? deviceSession.DeviceName;
            deviceSession.BrowserName = updateDeviceSessionDto.BrowserName ?? deviceSession.BrowserName;
            deviceSession.BrowserVersion = updateDeviceSessionDto.BrowserVersion ?? deviceSession.BrowserVersion;
            deviceSession.OperatingSystem = updateDeviceSessionDto.OperatingSystem ?? deviceSession.OperatingSystem;
            deviceSession.DeviceType = updateDeviceSessionDto.DeviceType ?? deviceSession.DeviceType;
            deviceSession.DeviceModel = updateDeviceSessionDto.DeviceModel ?? deviceSession.DeviceModel;
            deviceSession.IPAddress = updateDeviceSessionDto.IPAddress ?? deviceSession.IPAddress;
            deviceSession.CountryCode = updateDeviceSessionDto.CountryCode ?? deviceSession.CountryCode;
            deviceSession.LastSeen = DateTime.UtcNow;
            deviceSession.LastModifiedOn = DateTime.UtcNow;
            deviceSession.LastModifiedBy = personId;
            await _deviceSessionRepo.Update(deviceSession);
            await _realtimeNotificationService.NotifyAll("DeviceSessionUpdated", new List<Role> { Role.Owner }, GetDetails(deviceSession));
            return new BaseResponse()
            {
                Status = true,
                Message = "Device Session Accepted"
            };
        }
        return new BaseResponse()
        {
            Status = false,
            Message = "Device Session Updated"
        };
    }
    public async Task<BaseResponse> AcceptDeviceSession(string sessionId, int personId)
    {
        var deviceSession = await _deviceSessionRepo.Get(x => x.SessionId == sessionId && x.IsRevoked == false);
        if (deviceSession != null)
        {
            deviceSession.IsTrusted = true;
            deviceSession.LastModifiedBy = personId;
            deviceSession.LastModifiedOn = DateTime.UtcNow;
            await _deviceSessionRepo.Update(deviceSession);
            await _realtimeNotificationService.NotifyAll("DeviceSessionAccepted", new List<Role> { Role.Owner, Role.Wife, Role.Child }, GetDetails(deviceSession));
            return new BaseResponse()
            {
                Status = true,
                Message = "Device Session Accepted"
            };
        }
        return new BaseResponse()
        {
            Status = false,
            Message = "Unable to update Device Session"
        };
    }
    public async Task<BaseResponse> RevokeDeviceSession(string deviceSessionId, string browserId, int personId)
    {
        var deviceSession = await _deviceSessionRepo.Get(x => x.SessionId == deviceSessionId && x.BrowserId == browserId && x.IsRevoked == false);
        if (deviceSession != null)
        {
            deviceSession.IsRevoked = true;
            deviceSession.IsDeleted = true;
            deviceSession.DeletedBy = personId;
            deviceSession.DeletedOn = DateTime.UtcNow;
            await _deviceSessionRepo.Update(deviceSession);
            await _realtimeNotificationService.NotifyAll("RevokeDevcieSession", new List<Role> { Role.Owner, Role.Wife, Role.Child }, new
            {
                Id = deviceSession.Id,
                PersonId = deviceSession.PersonId
            });
        }
        return new BaseResponse()
        {
            Status = false,
            Message = "Unable to Revoke Device Session"
        };
    }
    public async Task<GetDeviceSessionDto> GetDeviceSession(Expression<Func<DeviceSession, bool>> expression)
    {
        var deviceSession = await _deviceSessionRepo.Get(expression);
        if (deviceSession != null)
        {
            return GetDetails(deviceSession);
        }
        return null;
    }
    public async Task<DeviceSessionsResponseModel> GetDeviceSessionByPerson(int personId)
    {
        var deviceSessions = await _deviceSessionRepo.GetByExpression(x => x.PersonId == personId && x.IsTrusted == true && x.IsDeleted == false);
        if (deviceSessions != null)
        {
            return new DeviceSessionsResponseModel()
            {
                Data = deviceSessions.Select(GetDetails).ToList(),
                Status = true,
                Message = "Device Sessions Retrieved"
            };
        }
        return new DeviceSessionsResponseModel()
        {
            Status = true,
            Message = "Device Sessions Retrieved"
        };
    }
    public async Task<DeviceSessionsResponseModel> GetAllDeviceSessions()
    {
        var deviceSessions = await _deviceSessionRepo.GetByExpression(x => x.IsDeleted == false);
        if (deviceSessions != null)
        {
            return new DeviceSessionsResponseModel()
            {
                Data = deviceSessions.Select(GetDetails).ToList(),
                Status = true,
                Message = "Device Sessions Retrieved"
            };
        }
        return new DeviceSessionsResponseModel()
        {
            Status = true,
            Message = "Device Sessions Retrieved"
        };
    }
    private GetDeviceSessionDto GetDetails(DeviceSession deviceSession)
    {
        return new GetDeviceSessionDto()
        {
            Id = deviceSession.Id,
            SessionId = deviceSession.SessionId,
            BrowserId = deviceSession.BrowserId,
            PersonId = deviceSession.PersonId,
            DeviceName = deviceSession.DeviceName,
            BrowserName = deviceSession.BrowserName,
            BrowserVersion = deviceSession.BrowserVersion,
            OperatingSystem = deviceSession.OperatingSystem,
            DeviceType = deviceSession.DeviceType,
            DeviceModel = deviceSession.DeviceModel,
            IPAddress = deviceSession.IPAddress,
            CountryCode = deviceSession.CountryCode,
            CreatedAt = DateTime.UtcNow,
            LastSeen = DateTime.UtcNow,
            IsRevoked = false,
            IsTrusted = false,
        };
    }
}