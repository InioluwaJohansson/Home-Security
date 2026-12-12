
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

    
    
}
