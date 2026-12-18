using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Home_Security.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Home_Security.Entities.Identity;
using Home_Security.Entities;
using Microsoft.Extensions.Options;
using Home_Security.Interfaces.Controls;
using Home_Security.RealTimeServices;
using System.Threading.Tasks;
using Home_Security.Interfaces.Services;
using Home_Security.Middleware;
namespace Home_Security.Authentication;

public class JWTAuthentication : Controller, IJWTAuthentication
{
    private readonly IAuthCache _authCache;
    private readonly IDeviceSessionService _deviceSessionService;
    private readonly IGeoLocationService _geolocationService;
    private readonly IRealtimeNotificationService _realtimeNotificationService;
    public IConfiguration _key;
    public JWTAuthentication(IAuthCache authCache, IDeviceSessionService deviceSessionService, IGeoLocationService geolocationService, IRealtimeNotificationService realtimeNotificationService, IConfiguration config)
    {
        _authCache = authCache;
        _deviceSessionService = deviceSessionService;
        _geolocationService = geolocationService;
        _realtimeNotificationService = realtimeNotificationService;
        _key = config.GetSection("Jwt");
    }
    public async Task<string> GenerateToken(GetUserDto getUserDto, HttpRequest httpToken)
    {
        List<Claim> claims = new List<Claim>();
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenKey = Encoding.ASCII.GetBytes(_key["SecretKey"]);
        claims.Add(new Claim("UserId", getUserDto.Id.ToString()));
        claims.Add(new Claim("PersonId", getUserDto.PersonId.ToString()));
        claims.Add(new Claim("UserName", getUserDto.UserName.ToString()));
        claims.Add(new Claim("RoleName", getUserDto.RoleName));
        claims.Add(new Claim("AuthorizationCode", getUserDto.AuthorizationCode));
        claims.Add(new Claim("TimeStamp", DateTime.Now.ToString()));
        var deviceSessionAuth =  _authCache._deviceSessionCache.Where(x => x.PersonId == getUserDto.PersonId && x.BrowserName == httpToken.Headers["BrowserId"].ToString() && x.OperatingSystem == httpToken.Headers["OperatingSystem"].ToString()).FirstOrDefault();
        if(deviceSessionAuth != null)
        {
            claims.Add(new Claim("SessionId", getUserDto.Id.ToString()));
            claims.Add(new Claim("SessionId", deviceSessionAuth.SessionId.ToString()));
            claims.Add(new Claim("BrowserId", deviceSessionAuth.BrowserId.ToString()));
            claims.Add(new Claim("DeviceName", deviceSessionAuth.DeviceName.ToString()));
            claims.Add(new Claim("BrowserName", deviceSessionAuth.BrowserName.ToString()));
            claims.Add(new Claim("BrowserVersion", deviceSessionAuth.BrowserVersion.ToString()));
            claims.Add(new Claim("OperatingSystem", deviceSessionAuth.OperatingSystem.ToString()));
            claims.Add(new Claim("DeviceType", deviceSessionAuth.DeviceType.ToString()));
            claims.Add(new Claim("DeviceModel", deviceSessionAuth.DeviceModel.ToString()));
            claims.Add(new Claim("IPAddress", deviceSessionAuth.IPAddress.ToString()));
            claims.Add(new Claim("CountryCode", deviceSessionAuth.CountryCode.ToString()));
        }
        else
        {
            var deviceSession = await _deviceSessionService.GetDeviceSession(x => x.PersonId == getUserDto.PersonId && x.BrowserName == httpToken.Headers["BrowserId"].ToString() && x.OperatingSystem == httpToken.Headers["OperatingSystem"].ToString());
            if(deviceSession == null) deviceSession = await CreateDeviceSession(httpToken, getUserDto.PersonId);
            claims.Add(new Claim("SessionId", deviceSession.SessionId.ToString()));
            claims.Add(new Claim("BrowserId", deviceSession.BrowserId.ToString()));
            claims.Add(new Claim("DeviceName", deviceSession.DeviceName.ToString()));
            claims.Add(new Claim("BrowserName", deviceSession.BrowserName.ToString()));
            claims.Add(new Claim("BrowserVersion", deviceSession.BrowserVersion.ToString()));
            claims.Add(new Claim("OperatingSystem", deviceSession.OperatingSystem.ToString()));
            claims.Add(new Claim("DeviceType", deviceSession.DeviceType.ToString()));
            claims.Add(new Claim("DeviceModel", deviceSession.DeviceModel.ToString()));
            claims.Add(new Claim("IPAddress", deviceSession.IPAddress.ToString()));
            claims.Add(new Claim("CountryCode", deviceSession.CountryCode.ToString()));
        }
        var tokenDescriptor = new SecurityTokenDescriptor()
        {
            Subject = new ClaimsIdentity(claims),
            IssuedAt = DateTime.Now,
            Expires = DateTime.UtcNow.AddDays(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey),SecurityAlgorithms.HmacSha256Signature),
            Audience = _key["Audience"] ?? "Home",
            Issuer = _key["Issuer"] ?? "Home_Security",
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
    public GetUserDto? GetUserFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_key["SecretKey"] ?? "HomeSecurity1234567890");
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = _key["Issuer"] ?? "Home_Security",
            ValidAudience = _key["Audience"] ?? "Home",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        try
        {
            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            var claims = principal.Claims;
            var timeStamp = DateTime.Parse(claims.First(x => x.Type == "TimeStamp").Value);
            if(timeStamp.AddDays(1) < DateTime.Now) return null;
            return new GetUserDto
            {
                Id = int.Parse(claims.First(x => x.Type == "UserId").Value),
                PersonId = int.Parse(claims.First(x => x.Type == "PersonId").Value),
                UserName = claims.First(x => x.Type == "UserName").Value,
                RoleName = claims.First(x => x.Type == "RoleName").Value,
                AuthorizationCode = claims.First(x => x.Type == "AuthorizationCode").Value
            };
        }
        catch
        {
            return null;
        }
    }
    public async Task<GetUserDto?> GetUserFromToken(HttpRequest token)
    {
        var browserStatus = await VerifyBrowserId(token);
        if(browserStatus)
        {
            var data = token.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_key["SecretKey"] ?? "HomeSecurity1234567890");
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = _key["Issuer"] ?? "Home_Security",
                ValidAudience = _key["Audience"] ?? "Home",
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
            try
            {
                var claims = tokenHandler.ValidateToken(data, validationParameters, out _).Claims;
                var timeStamp = DateTime.Parse(claims.First(x => x.Type == "TimeStamp").Value);
                if(timeStamp.AddDays(1) < DateTime.Now) return null;
                return new GetUserDto
                {
                    Id = int.Parse(claims.First(x => x.Type == "UserId").Value),
                    PersonId = int.Parse(claims.First(x => x.Type == "PersonId").Value),
                    UserName = claims.First(x => x.Type == "UserName").Value,
                    RoleName = claims.First(x => x.Type == "RoleName").Value,
                    AuthorizationCode = claims.First(x => x.Type == "AuthorizationCode").Value
                };
            }
            catch
            {
                return null;
            }
        }
        return null;
    }
    public string GenerateHardwareToken(GetHardwareDataDto getHardwareDataDto)
    {
        var claims = new List<Claim>
        {
            new("hardwareId", getHardwareDataDto.HardwareId),
            new("authKey", getHardwareDataDto.AuthKey),
            new Claim("UserId", getHardwareDataDto.Id.ToString()),
            new Claim("PersonId", getHardwareDataDto.PersonId.ToString()),
            new Claim("UserName", getHardwareDataDto.UserName.ToString()),
            new Claim("RoleName", getHardwareDataDto.RoleName),
            new Claim("AuthorizationCode", getHardwareDataDto.AuthorizationCode),
            new Claim("TimeStamp", DateTime.Now.ToString())
        };
        var credentials = new SigningCredentials(
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key["SecretKey"] ?? "HomeSecurity1234567890")), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(claims: claims, expires: DateTime.MaxValue, signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public GetHardwareDataDto ValidateHardwareToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_key["SecretKey"] ?? "HomeSecurity1234567890");
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        try
        {
            if (string.IsNullOrEmpty(token))
                return null;
            var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
            var jwtToken = ((JwtSecurityToken)validatedToken).Claims;
            return new GetHardwareDataDto
            {
                Id = int.Parse(jwtToken.First(x => x.Type == "UserId").Value),
                PersonId = int.Parse(jwtToken.First(x => x.Type == "PersonId").Value),
                UserName = jwtToken.First(x => x.Type == "UserName").Value,
                RoleName = jwtToken.First(x => x.Type == "RoleName").Value,
                AuthorizationCode = jwtToken.First(x => x.Type == "AuthorizationCode").Value,
                HardwareId = jwtToken.First(x => x.Type == "HardwareId").Value,
                AuthKey = jwtToken.First(x => x.Type == "AuthKey").Value,
                Status = true
            };
        }
        catch (SecurityTokenExpiredException)
        {
            return null;
        }
        catch
        {
            return null;
        }
    }
    public async Task<GetDeviceSessionDto?> CreateDeviceSession(HttpRequest token, int personId)
    {
        var ipAddress = token.HttpContext.Connection.RemoteIpAddress;
        var deviceSession = new CreateDeviceSessionDto()
        {
            SessionId = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 30),
            BrowserId = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 30),
            PersonId = personId,
            DeviceName = token.Headers["DeviceName"].ToString(),
            BrowserName = token.Headers["BrowserName"].ToString(),
            BrowserVersion = token.Headers["BrowserVersion"].ToString(),
            OperatingSystem = token.Headers["OperatingSystem"].ToString(),
            DeviceType = token.Headers["DeviceType"].ToString(),
            DeviceModel = token.Headers["DeviceModel"].ToString(),
            IPAddress = ipAddress != null ? _geolocationService.GetCountryCode(ipAddress) : null,
            CountryCode = token.Headers["CountryCode"].ToString(),
        };
        return await _deviceSessionService.AddSession(deviceSession);
    }
    public string AssignBrowserId(HttpRequest token)
    {
        var tokenUserData = GetUserFromToken(token);
        if (tokenUserData != null && tokenUserData.Id != 0)
        {
            var browser = new BrowserCacheData()
            {
                BrowserId = Guid.NewGuid().ToString().Substring(0, 31).Replace("-", ""),
                JwtToken = token.Headers["Authorization"].ToString().Replace("Bearer ", ""),
                DateTime = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddHours(6),
            };
            _authCache._browserCache.Add(browser);
            return browser.BrowserId;
        }
        return "";
    }
    public async Task<bool> VerifyBrowserId(HttpRequest token)
    {
        var jwtToken = token.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var browserId = token.Headers["X-Browser-Id"].ToString();
        var browserData = _authCache._browserCache.FirstOrDefault(x => x.BrowserId == browserId);
        if(browserData != null)
        {
            if(browserData.ExpiryTime > DateTime.UtcNow  && browserData.JwtToken == jwtToken) return true;
            else if(browserData.ExpiryTime < DateTime.UtcNow && browserData.JwtToken == jwtToken)
            {
                _authCache._browserCache.Remove(browserData);
                var newBrowserId = AssignBrowserId(token);
                var user = GetUserFromToken(jwtToken) ?? new GetUserDto();
                await _realtimeNotificationService.NotifyAll("RefreshedBrowserId", user.Id, new{ 
                    BrowserId = newBrowserId
                });
                return true;
            }
        }
        return false;
    }
    public async Task RefreshBrowserId(CancellationToken cancellationToken)
    {
        while (true)
        {
            var data = _authCache._browserCache.Where(x => x.ExpiryTime < DateTime.UtcNow).ToList();
            if(data != null)
            {
                _authCache._browserCache.RemoveAll(x => x.ExpiryTime < DateTime.UtcNow);
            }
            await Task.Delay(TimeSpan.FromMinutes(3), cancellationToken);
        }
    }
    public GetAuthControlInfoDto? GetUserData(HttpRequest token)
    {
        var data = token.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_key["SecretKey"] ?? "HomeSecurity1234567890");
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = _key["Issuer"] ?? "Home_Security",
            ValidAudience = _key["Audience"] ?? "Home",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        var user = tokenHandler.ValidateToken(data, validationParameters, out _).Claims;
        var timeStamp = DateTime.Parse(user.First(x => x.Type == "TimeStamp").Value);
        if(timeStamp.AddDays(1) < DateTime.Now) return null;
        return new GetAuthControlInfoDto
        {
            AuthorizationCode = user.First(x => x.Type == "AuthorizationCode")?.Value,
            SessionId = user.First(x => x.Type == "SessionId")?.Value,
            BrowserId = user.First(x => x.Type == "BrowserId")?.Value,
            PersonId = int.Parse(user.First(x => x.Type == "PersonId").Value),
            DeviceName = user.First(x => x.Type == "DeviceName")?.Value,
            BrowserName = user.First(x => x.Type == "BrowserName")?.Value,
            BrowserVersion = user.First(x => x.Type == "BrowserVersion")?.Value,
            OperatingSystem = user.First(x => x.Type == "OperatingSystem")?.Value,
            DeviceType = user.First(x => x.Type == "DeviceType")?.Value,
            DeviceModel = user.First(x => x.Type == "DeviceModel")?.Value,
            IPAddress = user.First(x => x.Type == "IPAddress")?.Value,
            CountryCode = user.First(x => x.Type == "CountryCode")?.Value,
            CreatedAt = DateTime.UtcNow,
            LastSeen = DateTime.UtcNow,
        };
    }
}
public static class ClaimsPrincipalExtensions
{
    public static GetAuthControlInfoDto? GetCurrentUserInfo(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var personIdClaim = user.FindFirst("PersonId")?.Value;
        var authorizationCode = user.FindFirst(ClaimTypes.Authentication)?.Value;
        if (!int.TryParse(userIdClaim, out int userId) ||!int.TryParse(personIdClaim, out int personId))
        {
            return null;
        }
        return new GetAuthControlInfoDto
        {
            PersonId = personId,
            AuthorizationCode = authorizationCode ?? "",
        };
    }
}