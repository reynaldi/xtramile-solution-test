using WeatherApplication.Api.Data.Models;

namespace WeatherApplication.Api.Repositories.Abstractions
{
    public interface ICityRepository
    {
        Task<IEnumerable<City>> GetCitiesByCountryAsync(string countryIsoCode);
    }
}
