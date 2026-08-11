using Microsoft.AspNetCore.Mvc;
using WeatherApp.Services;

namespace WeatherApp.Controllers;

public class WeatherController : Controller
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    [Route("/")]
    public IActionResult Index()
    {
        var weatherDetails = _weatherService.GetWeatherDetails();

        return View(weatherDetails);
    }

    [HttpGet]
    [Route("/weather/{cityCode}")]
    public IActionResult City(string cityCode)
    {
        var weather = _weatherService.GetWeatherByCityCode(cityCode);

        if (weather == null)
        {
            return NotFound($"Weather details not found for city code: {cityCode}");
        }

        return View(weather);
    }
}