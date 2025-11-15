using WeatherApplication.Api.Data.Models;

namespace WeatherApplication.Api.Repositories.Abstractions
{
    public interface ICountryRepository
    {
        Task<IEnumerable<Country>> GetCountriesAsync();
        Task<Country?> GetCountryByIsoCodeAsync(string isoCode);
    }
}
