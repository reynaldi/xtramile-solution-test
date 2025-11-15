namespace WeatherApplication.Api.Data.Models
{
    public class Country
    {
        public string IsoCode { get; set; } = "";
        public string Name { get; set; } = "";

        public ICollection<City> Cities { get; set; } = [];
    }
}
