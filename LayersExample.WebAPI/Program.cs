namespace LayersExample.WebAPI
{
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.Identity.Abstractions;
    using Microsoft.Identity.Web;
    using Microsoft.Identity.Web.Resource;
    using LayersExample.Common;
    using LayersExample.Data;
    using LayersExample.Services;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// The main entry point for the LayersExample WebAPI application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Application entry point.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var appLogger = new AppLogger();

            builder.Services.AddSingleton<ILogger>(appLogger);

            builder.Services.AddScoped<IForecastingRepo>(s =>
            {
                var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
                var repo = new ForecastingRepo(connStr, appLogger);
                return repo;
            });
            builder.Services.AddScoped<IForecastingService, ForecastingService>();

            builder.Services.AddControllers();

            // I dont use swashbuckle but left this in place
            // NSWAG is better because it can also generate the clients
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
