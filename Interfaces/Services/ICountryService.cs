using Home_Security.Models.DTOs;

namespace Home_Security.Interfaces.Services;

public interface ICountryService
{
    public Task<BaseResponse> AddCountry(CreateCountryDto createCountryDto, int personId);
    public Task<BaseResponse> RemoveCountry(int countryId, int personId);
    public Task<CountryResponseModel> GetById(int countryId);
    public Task<CountriesResponseModel> GetAllCountries();
}