namespace Home_Security.Models.DTOs;

public class CreateFileDto
{
    public string FilePath { get; set; } = null!;
    public string? ContentType { get; set; }
    public string? OriginalName { get; set; }
}
public class FileData
{
    public FileStream Content { get; set; } = null!;
    public string ContentType { get; set; } = null!;
}