using WeatherApplication.Api.Data.Models;

namespace WeatherApplication.Api.Repositories.Abstractions
{
    public interface IWeatherRepository
    {
        Task<OpenWeatherResponse?> GetWeatherByCityAsync(string cityName);
    }
}
