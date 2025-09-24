namespace LayersExample.WebAPI.Controllers
{
    using LayersExample.Common;
    using LayersExample.Services;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Identity.Web.Resource;

    /// <summary>
    /// Controller for handling weather forecast requests.
    /// </summary>
    [ApiController]
    [Route("[controller]")]    
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IForecastingService _forecastingService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WeatherForecastController"/> class.
        /// </summary>
        /// <param name="forecastingService">The forecasting service to retrieve weather data.</param>
        /// <param name="logger">The logger instance for logging operations.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="forecastingService"/> or <paramref name="logger"/> is null.
        /// </exception>
        public WeatherForecastController(IForecastingService forecastingService, ILogger logger)
        {
            _forecastingService = forecastingService ?? throw new ArgumentNullException(nameof(forecastingService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets the weather forecasts.
        /// </summary>
        /// <returns>A list of <see cref="WeatherForecast"/> objects.</returns>
        [HttpGet(Name = "GetWeatherForecast")]
        public List<WeatherForecast> Get()
        {
            try
            {
                var returnValue = _forecastingService.GetWeatherForecasts();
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
