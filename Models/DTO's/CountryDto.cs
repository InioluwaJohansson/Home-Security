using Home_Security.Models.Enums;
namespace Home_Security.Models.DTOs;
public class CreateCountryDto
{
    public string CountryName { get; set; }
    public string CountryCode { get; set; }
}
public class UpdateCountryDto
{
    public int Id { get; set; }
    public string CountryName { get; set; }
    public string CountryCode { get; set; }
}
public class GetCountryDto
{
    public int Id { get; set; }
    public string CountryName { get; set; }
    public string CountryCode { get; set; }
}
public class CountryResponseModel : BaseResponse
{
    public GetCountryDto Data { get; set; }
}
public class CountriesResponseModel : BaseResponse
{
    public ICollection<GetCountryDto> Data { get; set; } = new HashSet<GetCountryDto>();
}