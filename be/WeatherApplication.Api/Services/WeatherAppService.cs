using AutoMapper;
using WeatherApplication.Api.Dtos;
using WeatherApplication.Api.Repositories.Abstractions;
using WeatherApplication.Api.Services.Abstractions;

namespace WeatherApplication.Api.Services
{
    public class WeatherAppService(
        IWeatherRepository weatherRepository, 
        ICountryRepository countryRepository, 
        ICityRepository cityRepository, 
        IMapper mapper
        ) : IWeatherAppService
    {
        private readonly IWeatherRepository _weatherRepository = weatherRepository;
        private readonly ICityRepository _cityRepository = cityRepository;
        private readonly ICountryRepository _countryRepository = countryRepository;
        private readonly IMapper _mapper = mapper;

        public async Task<WeatherResponseDto> GetWeatherAsync(string city)
        {
            var response = await _weatherRepository.GetWeatherByCityAsync(city);
            if (response == null)
            {
                return new();
            }
            var result = _mapper.Map<WeatherResponseDto>(response);
            result.TempF = KelvinToFahrenheit(response.Main.Temp);
            result.TempC = KelvinToCelsius(response.Main.Temp);
            return result;
        }

        public async Task<ICollection<CityDto>> GetCitiesByCountryAsync(string countryIsoCode)
        {
            var cities = await _cityRepository.GetCitiesByCountryAsync(countryIsoCode);
            var result = _mapper.Map<ICollection<CityDto>>(cities);

            return result;
        }

        public async Task<ICollection<CountryDto>> GetAllCountriesWithCitiesAsync()
        {
            var countries = await _countryRepository.GetCountriesAsync();
            var result = _mapper.Map<ICollection<CountryDto>>(countries);

            return result;
        }

        public static double KelvinToCelsius(double kelvin) => Math.Round(kelvin - 273.15, 2);
        public static double KelvinToFahrenheit(double kelvin) => Math.Round((kelvin - 273.15) * 9 / 5 + 32, 2);
    }
}
