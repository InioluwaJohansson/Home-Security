using Home_Security.Models.DTOs;
namespace Home_Security.Interfaces.Services;

public interface IFileService
{
    public Task<string> CreateFile(CreateFileDto createFileDto, int personId);
    public Task<FileData?> GetFile(string fileId);
    public Task<bool> DeleteFile(string fileId);
}