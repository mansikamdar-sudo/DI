using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;


namespace WeatherAppDI.ViewComponents;

public class CityWeatherViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(CityWeather cityWeather)
    {
        string cssClass;

        if (cityWeather.TemperatureFahrenheit < 44)
        {
            cssClass = "cold";
        }
        else if (cityWeather.TemperatureFahrenheit <= 74)
        {
            cssClass = "normal";
        }
        else
        {
            cssClass = "hot";
        }

        ViewBag.CssClass = cssClass;

        return View(cityWeather);
    }
}