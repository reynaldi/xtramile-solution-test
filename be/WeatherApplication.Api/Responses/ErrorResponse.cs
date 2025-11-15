namespace WeatherApplication.Api.Responses
{
    public class ErrorResponse(string errorMessage)
    {
        public string ErrorMessage { get; set; } = errorMessage;
    }
}
