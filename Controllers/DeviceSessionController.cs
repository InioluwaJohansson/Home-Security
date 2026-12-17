using Home_Security.Authentication;
using Home_Security.Interfaces.Controls;
using Home_Security.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

[Route("Home_Security/[controller]")]
[ApiController]
public class DeviceSessionController : Controller
{
    IDeviceSessionControl _deviceSessionControl;
    IJWTAuthentication _jwtAuthentication;
    public DeviceSessionController(IDeviceSessionControl deviceSessionControl, IJWTAuthentication jwtAuthentication)
    {
        _deviceSessionControl = deviceSessionControl;
        _jwtAuthentication = jwtAuthentication;
    }
    [Authorize]
    [HttpPost("AcceptDeviceSession")]
    public async Task<IActionResult> AcceptDeviceSession(string sessionId)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var DeviceSession = await _deviceSessionControl.AcceptDeviceSession(getAuthControlInfoDto, sessionId);
        if (DeviceSession.Status == true)
        {
            return Ok(DeviceSession);
        }
        return Ok(DeviceSession);
    }
    [Authorize]
    [HttpPut("RevokeDeviceSession")]
    public async Task<IActionResult> RevokeDeviceSession(string sessionId)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var deviceSession = await _deviceSessionControl.RevokeDeviceSession(getAuthControlInfoDto, sessionId);
        if (deviceSession.Status == true)
        {
            return Ok(deviceSession);
        }
        return Ok(deviceSession);
    }
    [Authorize]
    [HttpGet("GetDeviceSessionByPerson")]
    public async Task<IActionResult> GetDeviceSessionById()
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var deviceSession = await _deviceSessionControl.GetDeviceSessionByPerson(getAuthControlInfoDto);
        if (deviceSession.Status == true)
        {
            return Ok(deviceSession);
        }
        return Ok(deviceSession);
    }
    [Authorize]
    [HttpGet("GetAllDeviceSessions")]
    public async Task<IActionResult> GetAllDeviceSessions()
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var deviceSession = await _deviceSessionControl.GetAllDeviceSessions(getAuthControlInfoDto);
        if (deviceSession.Status == true)
        {
            return Ok(deviceSession);
        }
        return Ok(deviceSession);
    }
}
