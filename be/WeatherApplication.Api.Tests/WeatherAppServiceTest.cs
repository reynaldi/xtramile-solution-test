using AutoMapper;
using Moq;
using WeatherApplication.Api.Data.Models;
using WeatherApplication.Api.Dtos;
using WeatherApplication.Api.Repositories.Abstractions;
using WeatherApplication.Api.Services;

namespace WeatherApplication.Api.Tests
{
    public class WeatherAppServiceTests
    {
        [Fact]
        public async Task GetWeatherAsync_WhenGetWeatherByCityNotFound_ReturnsEmptyValue()
        {
            // Arrange
            var mockWeatherRepository = new Mock<IWeatherRepository>();
            var mockCountryRepository = new Mock<ICountryRepository>();
            var mockCityRepository = new Mock<ICityRepository>();
            var mockMapper = new Mock<IMapper>();

            var openWeatherResponse = new OpenWeatherResponse
            {
                Name = "Foo",
                Main = new MainInfo
                {
                    Humidity = 40,
                    Pressure = 500,
                    Temp = 300
                }
            };

            mockWeatherRepository.Setup(s => s.GetWeatherByCityAsync(It.IsAny<string>())).ReturnsAsync((OpenWeatherResponse?)null);

            var weatherAppService = new WeatherAppService(mockWeatherRepository.Object, mockCountryRepository.Object, mockCityRepository.Object, mockMapper.Object);

            // Act
            var result = await weatherAppService.GetWeatherAsync("London");

            // Assert
            Assert.Null(result.City);
            Assert.Null(result.Conditions);
            Assert.Null(result.Country);
        }

        [Fact]
        public async Task GetWeatherAsync_WhenGetWeatherByCityFound_ReturnsOkWithWeatherData()
        {
            // Arrange
            var mockWeatherRepository = new Mock<IWeatherRepository>();
            var mockCountryRepository = new Mock<ICountryRepository>();
            var mockCityRepository = new Mock<ICityRepository>();
            var mockMapper = new Mock<IMapper>();

            var openWeatherResponse = new OpenWeatherResponse
            {
                Name = "Foo",
                Main = new MainInfo
                {
                    Humidity = 40,
                    Pressure = 500,
                    Temp = 300
                }
            };


            mockWeatherRepository.Setup(s => s.GetWeatherByCityAsync(It.IsAny<string>())).ReturnsAsync(openWeatherResponse);

            
            mockMapper.Setup(m => m.Map<WeatherResponseDto>(openWeatherResponse))
                .Returns(new WeatherResponseDto 
                { 
                    City = openWeatherResponse.Name,
                    Humidity = 40 
                });

            var weatherAppService = new WeatherAppService(mockWeatherRepository.Object, mockCountryRepository.Object, mockCityRepository.Object, mockMapper.Object);

            // Act
            var result = await weatherAppService.GetWeatherAsync("London");

            // Assert
            Assert.Equal(80.33, result.TempF);
            Assert.Equal(26.85, result.TempC);
            Assert.Equal("Foo", result.City);
            Assert.Equal(40, result.Humidity);
        }

        [Fact]
        public async Task GetCitiesByCountryAsync_WillReturnListIfAny()
        {
            // Arrange
            var mockWeatherRepository = new Mock<IWeatherRepository>();
            var mockCountryRepository = new Mock<ICountryRepository>();
            var mockCityRepository = new Mock<ICityRepository>();
            var mockMapper = new Mock<IMapper>();

            var mockRepoResponse = new List<City>
            {
                new() 
                {
                    CountryIsoCode = "AA",
                    Id = 1,
                    Name = "Test1"    
                },
                new() 
                {
                    CountryIsoCode = "AA",
                    Id = 2,
                    Name = "Test2"    
                },
            };

            var mockMappedResponse = new List<CityDto>
            {
                new()
                {
                    CountryIsoCode = "AA",
                    Id = 1,
                    Name = "Test1" 
                },
                new() 
                {
                    CountryIsoCode = "AA",
                    Id = 2,
                    Name = "Test2"    
                },
            };

            mockCityRepository.Setup(s => s.GetCitiesByCountryAsync(It.IsAny<string>())).ReturnsAsync(mockRepoResponse);
            mockMapper.Setup(s => s.Map<ICollection<CityDto>>(mockRepoResponse)).Returns(mockMappedResponse);

            var weatherAppService = new WeatherAppService(mockWeatherRepository.Object, mockCountryRepository.Object, mockCityRepository.Object, mockMapper.Object);

            // Act
            var result = await weatherAppService.GetCitiesByCountryAsync("AA");
            
            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Test1", result.OrderBy(x => x.Name).First().Name);
            Assert.Equal("Test2", result.OrderBy(x => x.Name).ElementAt(1).Name);
        }

        [Fact]
        public async Task GetCitiesByCountryAsync_WillEmptyListIfNone()
        {
            // Arrange
            var mockWeatherRepository = new Mock<IWeatherRepository>();
            var mockCountryRepository = new Mock<ICountryRepository>();
            var mockCityRepository = new Mock<ICityRepository>();
            var mockMapper = new Mock<IMapper>();

            var mockRepoResponse = new List<City>();

            var mockMappedResponse = new List<CityDto>();

            mockCityRepository.Setup(s => s.GetCitiesByCountryAsync(It.IsAny<string>())).ReturnsAsync(mockRepoResponse);
            mockMapper.Setup(s => s.Map<ICollection<CityDto>>(mockRepoResponse)).Returns(mockMappedResponse);

            var weatherAppService = new WeatherAppService(mockWeatherRepository.Object, mockCountryRepository.Object, mockCityRepository.Object, mockMapper.Object);

            // Act
            var result = await weatherAppService.GetCitiesByCountryAsync("XX");
            
            // Assert
            Assert.Empty(result);
        }
        
        [Fact]
        public async Task GetAllCountriesWithCitiesAsync_WillReturnListIfAny()
        {
            // Arrange
            var mockWeatherRepository = new Mock<IWeatherRepository>();
            var mockCountryRepository = new Mock<ICountryRepository>();
            var mockCityRepository = new Mock<ICityRepository>();
            var mockMapper = new Mock<IMapper>();

            var mockRepoResponse = new List<Country>
            {
                new() 
                {
                    IsoCode = "AA",
                    Name = "Test1"   
                },
                new() 
                {
                    IsoCode = "BB",
                    Name = "Test2"    
                },
            };

            var mockMappedResponse = new List<CountryDto>
            {
                new()
                {
                    IsoCode = "AA",
                    Name = "Test1" 
                },
                new() 
                {
                    IsoCode = "BB",
                    Name = "Test2"    
                },
            };

            mockCountryRepository.Setup(s => s.GetCountriesAsync()).ReturnsAsync(mockRepoResponse);
            mockMapper.Setup(s => s.Map<ICollection<CountryDto>>(mockRepoResponse)).Returns(mockMappedResponse);

            var weatherAppService = new WeatherAppService(mockWeatherRepository.Object, mockCountryRepository.Object, mockCityRepository.Object, mockMapper.Object);

            // Act
            var result = await weatherAppService.GetAllCountriesWithCitiesAsync();
            
            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Test1", result.OrderBy(x => x.Name).First().Name);
            Assert.Equal("Test2", result.OrderBy(x => x.Name).ElementAt(1).Name);
        }

        [Fact]
        public async Task GetAllCountriesWithCitiesAsync_WillEmptyListIfNone()
        {
           // Arrange
            var mockWeatherRepository = new Mock<IWeatherRepository>();
            var mockCountryRepository = new Mock<ICountryRepository>();
            var mockCityRepository = new Mock<ICityRepository>();
            var mockMapper = new Mock<IMapper>();

            var mockRepoResponse = new List<Country>();

            var mockMappedResponse = new List<CountryDto>();

            mockCountryRepository.Setup(s => s.GetCountriesAsync()).ReturnsAsync(mockRepoResponse);
            mockMapper.Setup(s => s.Map<ICollection<CountryDto>>(mockRepoResponse)).Returns(mockMappedResponse);

            var weatherAppService = new WeatherAppService(mockWeatherRepository.Object, mockCountryRepository.Object, mockCityRepository.Object, mockMapper.Object);

            // Act
            var result = await weatherAppService.GetAllCountriesWithCitiesAsync();
            
            // Assert
            Assert.Empty(result);
        }
        
    }
}