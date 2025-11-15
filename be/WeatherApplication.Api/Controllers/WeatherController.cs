using Microsoft.AspNetCore.Mvc;
using WeatherApplication.Api.Responses;
using WeatherApplication.Api.Services.Abstractions;

namespace WeatherApplication.Api.Controllers
{
    [ApiController]
    [Route("api/weather")]
    public class WeatherController(IWeatherAppService weatherAppService) : Controller
    {
        private readonly IWeatherAppService _weatherAppService = weatherAppService;

        /// <summary>
        /// Get the weather of the selected city
        /// </summary>
        /// <param name="cityName"></param>
        /// <returns>Returns current weather of selected city</returns>
        [HttpGet("{cityName}")]
        public async Task<IActionResult> Get(string cityName)
        {
            try
            {
                var weather = await _weatherAppService.GetWeatherAsync(cityName);
                return Ok(weather);
            }
            catch (Exception ex)
            {
                return Ok(new ErrorResponse(ex.Message));
            } 
        }
    }
}
