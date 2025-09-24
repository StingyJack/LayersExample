namespace LayersExample.Data
{
    using LayersExample.Common;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Provides methods to retrieve weather forecast data from a data source.
    /// </summary>
    public class ForecastingRepo : IForecastingRepo
    {
        private readonly ILogger _logger;
        private readonly string _connString;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForecastingRepo"/> class.
        /// </summary>
        /// <param name="connString">The connection string used to access the data source.</param>
        /// <param name="logger">The logger instance for logging operations.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="connString"/> is null or whitespace, or <paramref name="logger"/> is null.
        /// </exception>
        public ForecastingRepo(string connString, ILogger logger)
        {
            _connString = connString.NullIfWhitespace() ?? throw new ArgumentNullException(nameof(connString));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Predefined weather summary descriptions.
        /// </summary>
        private static readonly string[] _summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        /// <summary>
        /// Retrieves a list of weather forecasts.
        /// </summary>
        /// <returns>
        /// A <see cref="List{WeatherForecast}"/> containing weather forecast data.
        /// </returns>
        public List<WeatherForecast> GetWeatherForecasts()
        {
            //this could open a connection to a database, reach out to another API, read files from disk, etc. 
            //for this example I just moved the code from the ASP.NET WebAPI template project's controller class

            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = _summaries[Random.Shared.Next(_summaries.Length)]
            }).ToList();
        }
    }
}
