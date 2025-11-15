using WeatherApplication.Api.Dtos;

namespace WeatherApplication.Api.Services.Abstractions
{
    public interface IWeatherAppService
    {
        Task<WeatherResponseDto> GetWeatherAsync(string city);
        Task<ICollection<CityDto>> GetCitiesByCountryAsync(string countryIsoCode);
        Task<ICollection<CountryDto>> GetAllCountriesWithCitiesAsync();
    }
}
