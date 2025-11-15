using Microsoft.AspNetCore.Mvc;
using WeatherApplication.Api.Services.Abstractions;

namespace WeatherApplication.Api.Controllers
{
    [ApiController]
    [Route("api/countries")]
    public class CountriesController(IWeatherAppService weatherAppService) : Controller
    {
        private readonly IWeatherAppService _weatherAppService = weatherAppService;

        /// <summary>
        /// Get all countries
        /// </summary>
        /// <returns>Returns a list of countries</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var countries = await _weatherAppService.GetAllCountriesWithCitiesAsync();
            return Ok(countries);
        }

        /// <summary>
        /// Get cities by country code
        /// </summary>
        /// <param name="countryCode"></param>
        /// <returns>Returns a list of cities</returns>
        [HttpGet("{countryCode}/cities")]
        public async Task<IActionResult> Cities(string countryCode)
        {
            var cities = await _weatherAppService.GetCitiesByCountryAsync(countryCode);
            if (cities.Count == 0) return NotFound();
            return Ok(cities);
        }
    }
}
