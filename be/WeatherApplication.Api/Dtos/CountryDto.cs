namespace WeatherApplication.Api.Dtos
{
    public class CountryDto
    {
        public string IsoCode { get; set; } = "";
        public string Name { get; set; } = "";

        public ICollection<CityDto> Cities { get; set; }
    }
}
