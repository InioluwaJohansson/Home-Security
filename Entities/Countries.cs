using Home_Security.Contracts;
namespace Home_Security.Entities;
public class Countries : AuditableEntity
{
    public string CountryName { get; set; }
    public string CountryCode { get; set; }
}