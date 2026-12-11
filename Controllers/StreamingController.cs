
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace Home_Security.Controllers;

[ApiController]
[Route("Streaming")]
[Authorize]
public class StreamingController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly FileExtensionContentTypeProvider _contentTypes = new();

    public StreamingController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet("{cameraId}/hls/{**resource}")]
    public async Task<IActionResult> GetHlsResource(string cameraId, string resource)
    {
        // TODO: Check that the authenticated PersonId
        // is authorized to access this camera.

        var cameraDirectory = Path.Combine(
            _environment.ContentRootPath,
            "storage",
            "Cameras",
            cameraId,
            "Live");

        var root = Path.GetFullPath(cameraDirectory)
            .TrimEnd(Path.DirectorySeparatorChar) +
            Path.DirectorySeparatorChar;

        var fullPath = Path.GetFullPath(
            Path.Combine(cameraDirectory, resource)
        );

        if (!fullPath.StartsWith(
            root,
            StringComparison.OrdinalIgnoreCase))
            return BadRequest();

        var extension = Path.GetExtension(fullPath).ToLowerInvariant();

        var allowedExtensions = new[]
        {
            ".m3u8", ".ts", ".m4s", ".key"
        };

        if (!allowedExtensions.Contains(extension))
            return BadRequest();

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        var contentType = extension switch
        {
            ".m3u8" => "application/vnd.apple.mpegurl",
            ".ts" => "video/mp2t",
            ".m4s" => "video/iso.segment",
            ".key" => "application/octet-stream",
            _ => "application/octet-stream"
        };

        Response.Headers.CacheControl = "no-store, private";

        return PhysicalFile(
            fullPath,
            contentType,
            enableRangeProcessing: true
        );
    }
}
