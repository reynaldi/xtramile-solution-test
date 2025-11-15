namespace WeatherApplication.Api.Dtos
{
    public class CityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string CountryIsoCode { get; set; } = "";
    }
}
