using Microsoft.EntityFrameworkCore;
using WeatherApplication.Api.Data;
using WeatherApplication.Api.Data.Models;
using WeatherApplication.Api.Repositories.Abstractions;

namespace WeatherApplication.Api.Repositories
{
    public class CountryRepository(WeatherDbContext dbContext) : ICountryRepository
    {
        private readonly WeatherDbContext _dbContext = dbContext;

        public async Task<IEnumerable<Country>> GetCountriesAsync()
        {
            return await _dbContext.Countries.Include(e => e.Cities).ToListAsync();
        }

        public async Task<Country?> GetCountryByIsoCodeAsync(string isoCode)
        {
            return await _dbContext.Countries
                .Include(e => e.Cities)
                .FirstOrDefaultAsync(country => country.IsoCode == isoCode);
        }
    }
}
