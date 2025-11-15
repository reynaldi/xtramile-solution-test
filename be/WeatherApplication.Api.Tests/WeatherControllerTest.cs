using Microsoft.AspNetCore.Mvc;
using Moq;
using WeatherApplication.Api.Controllers;
using WeatherApplication.Api.Dtos;
using WeatherApplication.Api.Responses;
using WeatherApplication.Api.Services.Abstractions;

namespace WeatherApplication.Api.Tests
{
    public class WeatherControllerTest
    {
        [Fact]
        public async Task Get_When3rdPartyReturnError()
        {
            // Arrange
            var mockWeatherAppService = new Mock<IWeatherAppService>();
            var expectedResponse = "OpenWeather request failed";

            mockWeatherAppService.Setup(s => s.GetWeatherAsync(It.IsAny<string>()))
                .Throws(new Exception(expectedResponse));

            var weatherController = new WeatherController(mockWeatherAppService.Object);

            // Act
            var result = await weatherController.Get("NonExistingCity");

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var actualResult = Assert.IsType<ErrorResponse>(ok.Value);
            Assert.Equal(expectedResponse, actualResult.ErrorMessage);
        }

        [Fact]
        public async Task Get_WhenCityFound_ReturnsOkWithWeatherData()
        {
            // Arrange
            var mockWeatherAppService = new Mock<IWeatherAppService>();
            var weatherDto = new WeatherResponseDto { City = "London", TempC = 30.0 };
            mockWeatherAppService.Setup(s => s.GetWeatherAsync(It.IsAny<string>()))
                .ReturnsAsync(weatherDto);

            var weatherController = new WeatherController(mockWeatherAppService.Object);

            // Act
            var result = await weatherController.Get("London");

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var actualResult = Assert.IsType<WeatherResponseDto>(ok.Value);
            Assert.Equal("London", actualResult.City);
            Assert.Equal(30.0, actualResult.TempC);
        }
    }
}
