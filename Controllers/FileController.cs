using Home_Security.Authentication;
using Home_Security.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Home_Security.Controllers;

[ApiController]
[Route("Home_Security/[controller]")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly string _storagePath;
    private readonly IJWTAuthentication _jwtAuthentication;
    private IFileService _filesService;
    public FilesController(IFileService filesService, IWebHostEnvironment environment, IJWTAuthentication jwtAuthentication)
    {
        _filesService = filesService;
        _storagePath = Path.Combine(environment.ContentRootPath, "storage");
        _jwtAuthentication = jwtAuthentication;
    }
    [Authorize]
    [HttpGet("GetFile")]
    public async Task<IActionResult> GetFile(string filePath)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null) return Unauthorized("Unauthorized Action");
        if (string.IsNullOrWhiteSpace(filePath)) return BadRequest("File path is required.");
        var fullPath = Path.GetFullPath(Path.Combine(_storagePath, filePath));
        var rootPath = Path.GetFullPath(_storagePath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase)) return BadRequest("Invalid file path.");
        if (!System.IO.File.Exists(fullPath)) return NotFound("File not found.");
        return PhysicalFile(fullPath, "application/octet-stream", enableRangeProcessing: true);
    }
    [Authorize]
    [HttpGet("GetFileData")]
    public async Task<IActionResult> GetFileData(string fileId)
    {
        Console.WriteLine("FILE ID: " + fileId);
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null) return Unauthorized("Unauthorized Action");
        var fileData = await _filesService.GetFile(fileId);
        if (fileData == null) return NotFound("File not found.");
        return File(fileData.Content, fileData.ContentType, enableRangeProcessing: true);
    }
}