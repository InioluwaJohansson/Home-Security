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
                FileId = $"FILE{Guid.NewGuid().ToString().Replace("-", "").Substring(0, 30).ToUpper()}",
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
        if (file == null || string.IsNullOrWhiteSpace(file.FilePath))
            return null;
        try
        {
            var rootPath = Path.GetFullPath(_storagePath);
            var relativePath = file.FilePath.Replace('\\',Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(relativePath))
                return null;
            var fullPath = Path.GetFullPath(Path.Combine(rootPath, relativePath));
            var rootPrefix = rootPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(rootPrefix, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                return null;
            if (!File.Exists(fullPath))
                return null;
            var contentType = _contentTypeProvider.TryGetContentType(fullPath, out var detectedType)? detectedType : "application/octet-stream";
            return new FileData
            {
                Content = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan),
                ContentType = contentType
            };
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
        {
            return null;
        }
    }
    public async Task<bool> DeleteFile(string fileId)
    {
        var file = await _filesRepo.Get(x => x.FileId == fileId && !x.IsDeleted);
        if (file == null || string.IsNullOrWhiteSpace(file.FilePath))
            return false;
        try
        {
            var rootPath = Path.GetFullPath(_storagePath);
            var relativePath = file.FilePath.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(relativePath))
                return false;
            var fullPath = Path.GetFullPath(Path.Combine(rootPath, relativePath));
            var rootPrefix = rootPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(rootPrefix, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                return false;
            if (!File.Exists(fullPath))
                return false;
            File.Delete(fullPath);
            file.IsDeleted = true;
            file.LastModifiedOn = DateTime.UtcNow;
            await _filesRepo.Update(file);
            return true;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
        {
            return false;
        }
    }
}