using Home_Security.Contracts;
using Home_Security.Entities.Identity;
namespace Home_Security.Entities;
public class Files : AuditableEntity
{
    public string FileId { get; set; } = null!;
    public string FilePath { get; set; } = null!;
    public string? ContentType { get; set; }
    public string? OriginalName { get; set; }
}