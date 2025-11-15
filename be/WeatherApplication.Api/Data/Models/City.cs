namespace WeatherApplication.Api.Data.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string CountryIsoCode { get; set; } = "";
        public Country? Country { get; set; }
    }
}
