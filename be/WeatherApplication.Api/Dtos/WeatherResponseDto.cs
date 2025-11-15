namespace WeatherApplication.Api.Dtos
{
    public class WeatherResponseDto
    {
        public string City { get; set; }
        public string Country { get; set; }
        public DateTime TimeUtc { get; set; }
        public double TempF { get; set; }
        public double TempC { get; set; }
        public int Humidity { get; set; }
        public int Pressure { get; set; }
        public int Visibility { get; set; }
        public double WindSpeed { get; set; }
        public int WindDirection { get; set; }
        public string Conditions { get; set; }
    }
}
