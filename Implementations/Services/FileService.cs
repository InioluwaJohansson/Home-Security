using Home_Security.Entities;
using Home_Security.Entities.Identity;
using Home_Security.Interfaces.Repositories;
using Home_Security.Interfaces.Services;
using Home_Security.Models.DTOs;
using Home_Security.Models.Enums;
using Home_Security.RealTimeServices;
using Microsoft.AspNetCore.StaticFiles;

namespace Home_Security.Implementations.Services;

public class FileService : IFileService
{
    IFilesRepo _filesRepo;
    private readonly string _storagePath;
    private readonly FileExtensionContentTypeProvider _contentTypeProvider;
    public FileService(IFilesRepo filesRepo, IWebHostEnvironment environment)
    {
        _filesRepo = filesRepo;
        _storagePath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "storage"));
        _contentTypeProvider = new FileExtensionContentTypeProvider();
    }
    public async Task<string> CreateFile(CreateFileDto createFileDto, int personId)
    {
        if (createFileDto != null)
        {
            var file = new Files()
            {
                FileId = $"FILE{Guid.NewGuid().ToString().Replace("-", "").Substring(0, 40).ToUpper()}",
                FilePath = createFileDto.FilePath,
                ContentType = createFileDto.ContentType,
                OriginalName = createFileDto.OriginalName,
                IsDeleted = false,
                CreatedBy = personId,
                LastModifiedBy = personId,
                LastModifiedOn = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow,
            };
            await _filesRepo.Create(file);
            return file.FileId;
        }
        return null;
    }
    public async Task<FileData?> GetFile(string fileId)
    {
        var file = await _filesRepo.Get(x => x.FileId == fileId && !x.IsDeleted);
        if (file == null || string.IsNullOrWhiteSpace(file.FilePath)) return null;
        if (Path.IsPathRooted(file.FilePath)) return null;
        var fullPath = Path.GetFullPath(Path.Combine(_storagePath, file.FilePath));
        var rootPath = _storagePath.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(rootPath,StringComparison.OrdinalIgnoreCase)) return null;
        if (!File.Exists(fullPath)) return null;
        var contentType = !string.IsNullOrWhiteSpace(file.ContentType) ? file.ContentType: _contentTypeProvider.TryGetContentType(fullPath, out var type)? type : "application/octet-stream";
        return new FileData
        {
            Content = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read),
            ContentType = contentType
        };
    }
}