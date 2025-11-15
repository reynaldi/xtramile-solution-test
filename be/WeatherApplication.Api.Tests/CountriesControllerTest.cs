using Microsoft.AspNetCore.Mvc;
using Moq;
using WeatherApplication.Api.Controllers;
using WeatherApplication.Api.Dtos;
using WeatherApplication.Api.Responses;
using WeatherApplication.Api.Services.Abstractions;
using Xunit;

namespace WeatherApplication.Api.Tests
{
    public class CountriesControllerTest
    {
        [Fact]
        public async Task Index_WhenCountriesFound_ReturnsOkWithCountriesData()
        {
            // Arrange
            var mockWeatherAppService = new Mock<IWeatherAppService>();
            var countryDtos = new List<CountryDto>
            {
                new CountryDto { IsoCode = "GB", Name = "United Kingdom" },
                new CountryDto { IsoCode = "US", Name = "USA" }
            };
            mockWeatherAppService.Setup(s => s.GetAllCountriesWithCitiesAsync())
                .ReturnsAsync(countryDtos);

            var countriesController = new CountriesController(mockWeatherAppService.Object);

            // Act
            var result = await countriesController.Index();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var collectionResult = Assert.IsType<ICollection<CountryDto>>(ok.Value, exactMatch: false);
            
            Assert.True(collectionResult.Count == countryDtos.Count);
        }

        [Fact]
        public async Task Cities_WhenCitiesFound_ReturnsOkWithCitiesData()
        {
            // Arrange
            var mockWeatherAppService = new Mock<IWeatherAppService>();
            var countryIsoCode = "GB";
            var cityDtos = new List<CityDto>
            {
                new CityDto { Name = "London" },
                new CityDto { Name = "Manchester" }
            };
            mockWeatherAppService.Setup(s => s.GetCitiesByCountryAsync(countryIsoCode))
                .ReturnsAsync(cityDtos);

            var countriesController = new CountriesController(mockWeatherAppService.Object);
            var result = await countriesController.Cities(countryIsoCode);

            // Act
            var ok = Assert.IsType<OkObjectResult>(result);
            var collectionResult = Assert.IsType<ICollection<CityDto>>(ok.Value, exactMatch: false);
            Assert.True(collectionResult.Count == cityDtos.Count);
        }

        [Fact]
        public async Task Cities_WhenCitiesNotFound_ReturnsNotFound()
        {
            // Arrange
            var mockWeatherAppService = new Mock<IWeatherAppService>();
            var countryIsoCode = "GB";
            mockWeatherAppService.Setup(s => s.GetCitiesByCountryAsync(countryIsoCode))
                .ReturnsAsync(new List<CityDto>());

            var countriesController = new CountriesController(mockWeatherAppService.Object);
            var result = await countriesController.Cities(countryIsoCode);

            // Act
            var resultResult = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, resultResult.StatusCode);
        }
    }
}