using Microsoft.EntityFrameworkCore;
using WeatherApplication.Api.Data;
using WeatherApplication.Api.Data.Models;
using WeatherApplication.Api.Repositories.Abstractions;

namespace WeatherApplication.Api.Repositories
{
    public class CityRepository(WeatherDbContext dbContext) : ICityRepository
    {
        private readonly WeatherDbContext _dbContext = dbContext;

        public async Task<IEnumerable<City>> GetCitiesByCountryAsync(string countryIsoCode)
        {
            return await _dbContext.Cities
                .Where(city => city.CountryIsoCode == countryIsoCode)
                .ToListAsync();
        }
    }
}
