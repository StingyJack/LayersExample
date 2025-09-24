namespace LayersExample.Data
{
    using LayersExample.Common;

    /// <summary>
    /// Defines methods for retrieving weather forecast data from a data source.
    /// </summary>
    public interface IForecastingRepo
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
