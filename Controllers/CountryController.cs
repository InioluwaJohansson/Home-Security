using Home_Security.Authentication;
using Home_Security.Interfaces.Controls;
using Home_Security.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

[Route("Home_Security/[controller]")]
[ApiController]
public class CountryController : Controller
{
    ICountryControl _countryControl;
    IJWTAuthentication _jwtAuthentication;
    public CountryController(ICountryControl countryControl, IJWTAuthentication jwtAuthentication)
    {
        _countryControl = countryControl;
        _jwtAuthentication = jwtAuthentication;
    }
    [Authorize]
    [HttpPost("AddCountry")]
    public async Task<IActionResult> AddCountry([FromBody] CreateCountryDto createCountryDto)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var Country = await _countryControl.CreateCountry(getAuthControlInfoDto, createCountryDto);
        if (Country.Status == true)
        {
            return Ok(Country);
        }
        return Ok(Country);
    }
    [Authorize]
    [HttpPut("RemoveCountry")]
    public async Task<IActionResult> RemoveCountry(int countryId)
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var Country = await _countryControl.RemoveCountry(getAuthControlInfoDto, countryId);
        if (Country.Status == true)
        {
            return Ok(Country);
        }
        return Ok(Country);
    }
    [Authorize]
    [HttpGet("GetCountryById")]
    public async Task<IActionResult> GetCountryById(GetAuthControlInfoDto getAuthControlInfoDto, int id)
    {
        var Country = await _countryControl.GetCountryById(getAuthControlInfoDto, id);
        if (Country.Status == true)
        {
            return Ok(Country);
        }
        return Ok(Country);
    }
    [Authorize]
    [HttpGet("GetAllCountries")]
    public async Task<IActionResult> GetAllCountries()
    {
        var user = await _jwtAuthentication.GetUserFromToken(Request);
        if (user == null)
            return Unauthorized();
        var getAuthControlInfoDto = new GetAuthControlInfoDto(){
            PersonId = user.PersonId,
            AuthorizationCode = user.AuthorizationCode,
        };
        var Country = await _countryControl.GetAllCountries(getAuthControlInfoDto);
        if (Country.Status == true)
        {
            return Ok(Country);
        }
        return Ok(Country);
    }
}
