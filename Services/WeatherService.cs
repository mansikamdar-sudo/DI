using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService : IWeatherService
{
    private readonly List<CityWeather> _weatherData;

    public WeatherService()
    {
        _weatherData = new List<CityWeather>
        {
            new CityWeather
            {
                CityUniqueCode = "LDN",
                CityName = "London",
                DateAndTime = new DateTime(2030, 1, 1, 8, 0, 0),
                TemperatureFahrenheit = 33
            },

            new CityWeather
            {
                CityUniqueCode = "NYC",
                CityName = "New York",
                DateAndTime = new DateTime(2030, 1, 1, 3, 0, 0),
                TemperatureFahrenheit = 60
            },

            new CityWeather
            {
                CityUniqueCode = "PAR",
                CityName = "Paris",
                DateAndTime = new DateTime(2030, 1, 1, 9, 0, 0),
                TemperatureFahrenheit = 82
            }
        };
    }

    public List<CityWeather> GetWeatherDetails()
    {
        return _weatherData;
    }

    public CityWeather? GetWeatherByCityCode(string cityCode)
    {
        return _weatherData.FirstOrDefault(
            c => c.CityUniqueCode.Equals(
                cityCode,
                StringComparison.OrdinalIgnoreCase));
    }
}