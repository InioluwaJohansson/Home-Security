using Home_Security.Entities.Identity;
using Home_Security.Interfaces.Controls;
using Home_Security.Interfaces.Services;
using Home_Security.Models.DTOs;
using Home_Security.Models.Enums;
namespace Home_Security.Implementations.Controls;

public class CountryControl : ICountryControl
{
    IAuthControl _authControl;
    ICountryService _countryService;
    public CountryControl(IAuthControl authControl, ICountryService countryService)
    {
        _authControl = authControl;
        _countryService = countryService;
    }
    public async Task<BaseResponse> CreateCountry(GetAuthControlInfoDto getAuthControlInfoDto, CreateCountryDto createCountryDto)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false && auth.Role == Role.Owner)
        {
            var country = await _countryService.AddCountry(createCountryDto, auth.Id);
            return country;
        }
        return _authControl.AuthFaliure();
    }
    public async Task<BaseResponse> RemoveCountry(GetAuthControlInfoDto getAuthControlInfoDto, int countryId)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false)
        {
            var country = await _countryService.RemoveCountry(countryId, auth.Id);
            return country;
        }
        return _authControl.AuthFaliure();
    }
    public async Task<CountryResponseModel> GetCountryById(GetAuthControlInfoDto getAuthControlInfoDto, int id)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false && auth.Role == Role.Owner)
        {
            var country = await _countryService.GetById(id);
            return country;

        }
        return new CountryResponseModel()
        {
            Data = null,
            Status = _authControl.AuthFaliure().Status,
            Message = _authControl.AuthFaliure().Message
        };
    }
    public async Task<CountriesResponseModel> GetAllCountries(GetAuthControlInfoDto getAuthControlInfoDto)
    {
        var auth = await _authControl.GetAuthDetails(getAuthControlInfoDto.PersonId, getAuthControlInfoDto.AuthorizationCode);
        if (auth.Status != false && auth.Role == Role.Owner)
        {
            var country = await _countryService.GetAllCountries();
            return country;
        }
        return new CountriesResponseModel()
        {
            Data = null,
            Status = _authControl.AuthFaliure().Status,
            Message = _authControl.AuthFaliure().Message
        };
    }
}