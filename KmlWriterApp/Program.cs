using Dapper;
using KmlWriterApp.Data;
using KmlWriterApp.Data.Interfaces;
using KmlWriterApp.Models;
using KmlWriterApp.Repositories;
using KmlWriterApp.Services;
using KmlWriterApp.Services.Output;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
// using RecordDB.Repositories;
// using RecordDB.Services;
// using RecordDB.Data.Interfaces;
// using RecordDB.Data;
// using RecordDB.Services.Output;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Data;

namespace KmlWriterApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // Configure Serilog early to capture startup logs
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Async(a => a.Console())
                .CreateLogger();

            try
            {
                Log.Information("Application starting up...");

                var host = Host.CreateDefaultBuilder(args)
                    .ConfigureAppConfiguration((hostingContext, config) =>
                    {
                        config.SetBasePath(Directory.GetCurrentDirectory());
                        config.AddJsonFile("appsettings.json", optional: false);

                        // Optional: Add environment-specific config
                        var env = hostingContext.HostingEnvironment;
                        config.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);
                    })
                    .ConfigureServices((context, services) =>
                    {
                        // Your existing service registrations
                        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
                        services.AddScoped<IDbConnection>(sp =>
                            sp.GetRequiredService<IDbConnectionFactory>().CreateConnection());

                        services.AddScoped<IDataAccess, DataAccess>();
                        services.AddScoped<ILocationRepository, LocationRepository>();

                        services.AddScoped<LocationDbService>();
                        services.AddScoped<KmlService>();

                        services.AddSingleton<IOutputService, ConsoleOutputService>();
                    })
                    .UseSerilog() // This will use the logger we configured above
                    .Build();

                var locationDbService = host.Services.GetRequiredService<LocationDbService>();
                var kmlService = host.Services.GetRequiredService<KmlService>();

                var locations = await locationDbService.RunDatabaseOperations();

                await kmlService.GenerateKmlFileAsync(locations);

                Log.Information("Process completed successfully");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "An unhandled exception occurred in KmlWriterApp.");
            }
            finally
            {
                Log.CloseAndFlush();
            }

        }
    }
}
