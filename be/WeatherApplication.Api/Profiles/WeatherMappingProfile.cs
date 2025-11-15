using AutoMapper;
using WeatherApplication.Api.Data.Models;
using WeatherApplication.Api.Dtos;
using WeatherApplication.Api.Services;

namespace WeatherApplication.Api.Profiles
{
    public class WeatherMappingProfile : Profile
    {
        public WeatherMappingProfile()
        {
            CreateMap<OpenWeatherResponse, WeatherResponseDto>()
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Sys.Country))
                .ForMember(dest => dest.Humidity, opt => opt.MapFrom(src => src.Main.Humidity))
                .ForMember(dest => dest.Pressure, opt => opt.MapFrom(src => src.Main.Pressure))
                .ForMember(dest => dest.Visibility, opt => opt.MapFrom(src => src.Visibility))
                .ForMember(dest => dest.WindSpeed, opt => opt.MapFrom(src => src.Wind.Speed))
                .ForMember(dest => dest.WindDirection, opt => opt.MapFrom(src => src.Wind.Deg))
                .ForMember(dest => dest.Conditions, opt => opt.MapFrom(src => src.Weather.FirstOrDefault()!.Main))
                .ForMember(dest => dest.TimeUtc, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.TempF, opt => opt.Ignore())
                .ForMember(dest => dest.TempC, opt => opt.Ignore())
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Name));

            CreateMap<City, CityDto>();
            CreateMap<Country, CountryDto>()
                .ForMember(dest => dest.Cities, opt => opt.MapFrom(src => src.Cities));
        }
    }
}
