using Home_Security.Models.DTOs;
namespace Home_Security.Interfaces.Controls;
public interface ICountryControl
{
    public Task<BaseResponse> CreateCountry(GetAuthControlInfoDto getAuthControlInfoDto, CreateCountryDto createCountryDto);
    public Task<BaseResponse> RemoveCountry(GetAuthControlInfoDto getAuthControlInfoDto, int countryId);
    public Task<CountryResponseModel> GetCountryById(GetAuthControlInfoDto getAuthControlInfoDto, int id);
    public Task<CountriesResponseModel> GetAllCountries(GetAuthControlInfoDto getAuthControlInfoDto);
}