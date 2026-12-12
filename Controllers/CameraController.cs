using Home_Security.Authentication;
using Home_Security.Interfaces.Controls;
using Home_Security.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using System.Collections.Generic;
using System.Security.Claims;

[Route("Home_Security/[controller]")]
[ApiController]
public class CameraController : Controller
{
    ICameraControl _cameraControl;
    IJWTAuthentication _jwtAuthentication;
    private readonly IWebHostEnvironment _environment;
    private readonly FileExtensionContentTypeProvider _contentTypes = new();
    public CameraController(ICameraControl cameraControl, IJWTAuthentication jwtAuthentication, IWebHostEnvironment environment)
    {
        _cameraControl = cameraControl;
        _jwtAuthentication = jwtAuthentication;
        _environment = environment;
    }
    [Authorize]
    [HttpPost("CreateCamera")]
    public async Task<IActionResult> CreateCamera([FromBody] CreateCameraDto createCameraDto)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.CreateCamera(getAuthControlInfoDto, createCameraDto);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPut("UpdateCamera")]
    public async Task<IActionResult> UpdateCamera([FromBody] UpdateCameraDto updateCameraDto)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.UpdateCamera(getAuthControlInfoDto, updateCameraDto);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPut("RestartCamera")]
    public async Task<IActionResult> RestartCamera(int id)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.RestartCamera(getAuthControlInfoDto, id);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPost("ToggleCamera")]
    public async Task<IActionResult> ToggleCamera(int id)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.ToggleCamera(getAuthControlInfoDto, id);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPost("GetCameraById")]
    public async Task<IActionResult> GetCameraById(int id)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.GetCameraById(getAuthControlInfoDto, id);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPost("GetAllCamerasBySectionId")]
    public async Task<IActionResult> GetAllCamerasBySectionId(int sectionId)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.GetAllCamerasBySectionId(getAuthControlInfoDto, sectionId);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPost("GetAllCamerasByRoomId")]
    public async Task<IActionResult> GetAllCamerasByRoomId(int roomId)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.GetAllCamerasByRoomId(getAuthControlInfoDto, roomId);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPost("GetAllCameras")]
    public async Task<IActionResult> GetAllCameras()
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.GetAllCameras(getAuthControlInfoDto);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [Authorize]
    [HttpPut("DeleteCamera")]
    public async Task<IActionResult> DeleteCamera(int cameraId)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.DeleteCamera(getAuthControlInfoDto, cameraId);
        if (camera.Status == true)
        {
            return Ok(camera);
        }
        return Ok(camera);
    }
    [HttpGet("{id}/hls/{**resource}")]
    public async Task<IActionResult> GetHlsResource(int id, string resource)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto()
        {
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var camera = await _cameraControl.GetCameraById(getAuthControlInfoDto, id);
        if (camera != null)
        {
            var cameraDirectory = Path.Combine(_environment.ContentRootPath, "storage", "Cameras", "hls", $"CAM_{camera.Data.CameraId}");

            var root = Path.GetFullPath(cameraDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

            var fullPath = Path.GetFullPath(Path.Combine(cameraDirectory, resource));

            if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return BadRequest();
            var extension = Path.GetExtension(fullPath).ToLowerInvariant();
            var allowedExtensions = new[]
            {
                ".m3u8", ".ts", ".m4s", ".key"
            };
            if (!allowedExtensions.Contains(extension)) return BadRequest();
            if (!System.IO.File.Exists(fullPath)) return NotFound();
            var contentType = extension switch
            {
                ".m3u8" => "application/vnd.apple.mpegurl",
                ".ts" => "video/mp2t",
                ".m4s" => "video/iso.segment",
                ".key" => "application/octet-stream",
                _ => "application/octet-stream"
            };
            Response.Headers.CacheControl = "no-store, private";
            return PhysicalFile(fullPath, contentType, enableRangeProcessing: true);
        }
        return NotFound();
    }
}
