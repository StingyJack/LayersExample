namespace LayersExample.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using LayersExample.Common;

    /// <summary>
    /// Defines methods for retrieving weather forecast data.
    /// </summary>
    public interface IForecastingService
    {
        /// <summary>
        /// Retrieves a list of weather forecasts.
        /// </summary>
        /// <returns>
        /// A <see cref="List{WeatherForecast}"/> containing weather forecast data.
        /// </returns>
        List<WeatherForecast> GetWeatherForecasts();
    }
}
