using Home_Security.Entities;
using Home_Security.Entities.Identity;
using Home_Security.Interfaces.Repositories;
using Home_Security.Interfaces.Services;
using Home_Security.Models.DTOs;
using Home_Security.Models.Enums;
using Home_Security.RealTimeServices;

namespace Home_Security.Implementations.Services;

public class CountryService : ICountryService
{
    ICountryRepo _countryRepo;
    IRealtimeNotificationService _realtime;
    public CountryService(ICountryRepo countryRepo, IHardwareService hardwareService, IRealtimeNotificationService realtime, IMqttService mqtt)
    {
        _countryRepo = countryRepo;
        _realtime = realtime;
    }
    public async Task<BaseResponse> AddCountry(CreateCountryDto createCountryDto, int personId)
    {
        var countryCheck = await _countryRepo.Get(x => x.CountryName == createCountryDto.CountryName);
        if (countryCheck != null && createCountryDto != null)
        {
            var country = new Countries()
            {
                CountryName = createCountryDto.CountryName,
                CountryCode = createCountryDto.CountryCode,
                IsDeleted = false,
                CreatedBy = personId,
                LastModifiedBy = personId,
                LastModifiedOn = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };
            country = await _countryRepo.Create(country);
            await _realtime.NotifyAll("CountryCreated", new List<Role> { Role.Owner }, GetDetails(country));
            return new BaseResponse()
            {
                Status = true,
                Message = "Country Successfully Added!"
            };
        }

        return new BaseResponse()
        {
            Status = false,
            Message = "Unable To Add Country!"
        };
    }
    public async Task<BaseResponse> RemoveCountry(int countryId, int personId)
    {
        var country = await _countryRepo.Get(x => x.Id == countryId);
        if (country != null)
        {
            await _countryRepo.Delete(country);
            var countryData = GetDetails(await _countryRepo.Update(country));
            await _realtime.NotifyAll("CountryRemoved", new List<Role> { Role.Owner }, countryData);
            return new BaseResponse()
            {
                Status = true,
                Message = "Country Removed Successfully!"
            };
        }
        return new BaseResponse()
        {
            Status = false,
            Message = "Unable To Remove Country!"
        };
    }
    public async Task<CountryResponseModel> GetById(int countryId)
    {
        var Country = await _countryRepo.Get(x => x.Id == countryId && x.IsDeleted == false);
        if (Country != null)
        {
            return new CountryResponseModel()
            {
                Data = GetDetails(Country),
                Status = true,
                Message = "Country Retrieved Successfully!"
            };
        }
        return new CountryResponseModel()
        {
            Data = null,
            Status = false,
            Message = "Unable To Retrieve Country!"
        };
    }
    public async Task<CountriesResponseModel> GetAllCountries()
    {
        var countrys = await _countryRepo.GetByExpression(x => x.IsDeleted == false);
        if (countrys != null)
        {
            return new CountriesResponseModel()
            {
                Data = countrys.Select(GetDetails).ToList(),
                Message = "Countrys Retrieved Successfully!",
                Status = true
            };
        }
        return new CountriesResponseModel()
        {
            Data = null,
            Message = "Unable To Retrieve Countrys!",
            Status = true
        };
    }
    public GetCountryDto GetDetails(Countries country)
    {
        return new GetCountryDto()
        {
            Id = country.Id,
            CountryName = country.CountryName,
            CountryCode = country.CountryCode,
        };
    }
}