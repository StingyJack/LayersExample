namespace LayersExample.Services
{
    using System.Collections.Generic;
    using LayersExample.Common;
    using LayersExample.Data;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Service for retrieving weather forecast data.
    /// </summary>
    public class ForecastingService : IForecastingService
    {
        private readonly IForecastingRepo _forecastingRepo;
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForecastingService"/> class.
        /// </summary>
        /// <param name="forecastingRepo">The repository for weather forecasts.</param>
        /// <param name="logger">The logger instance for logging operations.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="forecastingRepo"/> or <paramref name="logger"/> is null.
        /// </exception>
        public ForecastingService(IForecastingRepo forecastingRepo, ILogger logger)
        {
            _forecastingRepo = forecastingRepo ?? throw new ArgumentNullException(nameof(forecastingRepo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Retrieves a list of weather forecasts.
        /// </summary>
        /// <returns>A <see cref="List{WeatherForecast}"/> containing weather forecast data.</returns>
        public List<WeatherForecast> GetWeatherForecasts()
        {
            try
            {
                var returnValue = _forecastingRepo.GetWeatherForecasts();
                return returnValue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error when getting weather forecasts. {ex.Message}");                
                throw;
            }
        }
    }
}
