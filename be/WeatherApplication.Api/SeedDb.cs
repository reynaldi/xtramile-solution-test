using WeatherApplication.Api.Data;
using WeatherApplication.Api.Data.Models;

namespace WeatherApplication.Api
{
    public class SeedDb(WeatherDbContext context)
    {
        private readonly WeatherDbContext _context = context;

        public async Task SeedAsync()
        {
            if (_context.Countries.Any()) return;


            var us = new Country { IsoCode = "AU", Name = "Australia" };
            var id = new Country { IsoCode = "ID", Name = "Indonesia" };
            var jp = new Country { IsoCode = "JP", Name = "Japan" };


            _context.Countries.AddRange(us, id, jp);


            _context.Cities.AddRange(
            new City { Name = "Melbourne", CountryIsoCode = "AU" },
            new City { Name = "Sydney", CountryIsoCode = "AU" },
            new City { Name = "Brisbane", CountryIsoCode = "AU" },
            new City { Name = "Jakarta", CountryIsoCode = "ID" },
            new City { Name = "Bandung", CountryIsoCode = "ID" },
            new City { Name = "Surabaya", CountryIsoCode = "ID" },
            new City { Name = "Tokyo", CountryIsoCode = "JP" },
            new City { Name = "Osaka", CountryIsoCode = "JP" }
            );


            await _context.SaveChangesAsync();
        }
    }
}
