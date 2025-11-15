using RestSharp;
using WeatherApplication.Api.Data.Models;
using WeatherApplication.Api.Repositories.Abstractions;

namespace WeatherApplication.Api.Repositories
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly RestClient _client;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public WeatherRepository(IConfiguration config)
        {
            _apiKey = config["WeatherApi:ApiKey"] ?? throw new ArgumentNullException("OpenWeatherApiKey is not configured.");
            _baseUrl = config["WeatherApi:BaseUrl"] ?? throw new ArgumentNullException("OpenWeatherBaseUrl is not configured.");
            _client = new RestClient(_baseUrl);
        }

        public async Task<OpenWeatherResponse?> GetWeatherByCityAsync(string cityName)
        {
            var request = new RestRequest("weather", Method.Get);

            request.AddParameter("q", cityName);
            request.AddParameter("appid", _apiKey);

            var response = await _client.ExecuteAsync<OpenWeatherResponse>(request);

            if (!response.IsSuccessful || response.Data == null)
            {
                throw new Exception($"OpenWeather request failed: {response.ErrorMessage}");
            }

            return response.Data;
        }
    }
}
