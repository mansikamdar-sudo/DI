using WeatherApp.Models;

namespace WeatherApp.Services;

public interface IWeatherService
{
    List<CityWeather> GetWeatherDetails();

    CityWeather? GetWeatherByCityCode(string cityCode);
}