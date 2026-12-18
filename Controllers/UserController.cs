using BCrypt.Net;
﻿using Home_Security.Authentication;
using Home_Security.Interfaces.Controls;
using Home_Security.Interfaces.Services;
using Home_Security.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

[Route("Home_Security/[controller]")]
[ApiController]
public class UserController : Controller
{
    IUserService _userService;
    ITokenControl _tokenControl;
    IAuthControl _authControl;
    ITokenService _tokenService;
    IJWTAuthentication _jwtAuthentication;
    IConfiguration _config;
    public UserController(IUserService userService, ITokenService tokenService, ITokenControl tokenControl, IAuthControl authControl, IJWTAuthentication jwtAuthentication, IConfiguration config)
    {
        _userService = userService;
        _tokenService = tokenService;
        _tokenControl = tokenControl;
        _authControl = authControl;
        _jwtAuthentication = jwtAuthentication;
        _config = config;
    }
    [HttpGet("Login")]
    public async Task<IActionResult> Login(string userName, string password)
    {
        var user = await _userService.Login(userName, password);
        if (user.Status == true){
            user.Token = await _jwtAuthentication.GenerateToken(user.Data, Request);
            user.Data.AuthorizationCode = null;
            user.ImageUrl = _authControl.GetPersonById(user.Data.PersonId).PersonDetails.ImageUrl ?? null;
            return Ok(user);
        }
        return Ok(user);
    }
    [Authorize]
    [HttpPut("UpdateUserRole")]
    public async Task<IActionResult> UpdateUserRole(UpdateUserDto updateUserDto)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var getUser = await _userService.UpdateUserRole(updateUserDto);
        if (getUser.Status == true)
        {
            return Ok(getUser);
        }
        return Ok(getUser);
    }
    [Authorize]
    [HttpPut("ChangePassword")]
    public async Task<IActionResult> ChangePassword(UpdateUserPasswordDto updateUserPasswordDto)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var token = await _tokenService.VerifyToken(updateUserPasswordDto.TokenCode);
        if(token.Status == true)
        {
            var getUser = await _userService.ChangePassword(updateUserPasswordDto);
            if (getUser.Status == true)
            {
                return Ok(getUser);
            }
            return Ok(getUser);
        }
        return Ok(token);
    }
    [Authorize]
    [HttpPut("ChangeAuthorizationCode")]
    public async Task<IActionResult> ChangeAuthorizationCode(UpdateUserAuthorizationCode updateUserAuthorizationCode)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var token = await _tokenService.VerifyToken(updateUserAuthorizationCode.TokenCode);
        if(token.Status == true)
        {
            var getUser = await _userService.ChangeAuthorizationCode(updateUserAuthorizationCode);
            if (getUser.Status == true)
            {
                return Ok(getUser);
            }
            return Ok(getUser);
        }
        return Ok(token);
    }
    [Authorize]
    [HttpPost("GenerateToken")]
    public async Task<IActionResult> GenerateToken()
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var token = await _tokenControl.GenerateToken(getAuthControlInfoDto);
        if (token.Status == true)
        {
            return Ok(token);
        }
        return Ok(token);
    }
    [Authorize]
    [HttpPost("VerifyAuthCode")]
    public async Task<IActionResult> VerifyAuthCode(string authCode)
    {
        var user = _jwtAuthentication.GetUserFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        if (user == null)
            return Unauthorized();
        if (user != null && BCrypt.Net.BCrypt.EnhancedVerify(authCode, user.AuthorizationCode))
           return Ok(true);
        return Ok(false);
    }
    [Authorize]
    [HttpPost("RefreshLoginToken")]
    public async Task<IActionResult> RefreshLoginToken()
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        if (user != null){
            var data = new UserLoginResponse()
            {
                Data = user,
                Message = "Login Successful",
                Status = true,
            };
            data.ImageUrl = _authControl.GetPersonById(data.Data.PersonId).PersonDetails.ImageUrl ?? null;
            data.Token = await _jwtAuthentication.GenerateToken(data.Data, Request);
            data.Data.AuthorizationCode = null;
            return Ok(user);
        }
        return Unauthorized();
    }
    [HttpGet("GetSigningCredentials")]
    public async Task<IActionResult> GetSigningCredentials()
    {

        var user = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        if (user == null)
            return Unauthorized();
        if (user == "LocationTracker"){
            var data = new Credentials()
            {
                SecretKey = _config.GetSection("Jwt")["SecretKey"] ?? "",
                Issuer = _config.GetSection("Jwt")["Issuer"] ?? "",
                Audience = _config.GetSection("Jwt")["Audience"] ?? "",
                Token = _config.GetSection("Jwt")["SecretKey"] ?? "",
            };
            return Ok(data);
        }
        return Unauthorized();
    }
    [HttpGet("GetBrowserId")]
    public async Task<IActionResult> GetBrowserId()
    {
        return Ok(_jwtAuthentication.AssignBrowserId(Request));
    }
}
