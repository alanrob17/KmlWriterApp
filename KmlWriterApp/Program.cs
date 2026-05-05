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
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Data;
using System.Globalization;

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

                // Parse optional command-line start and end dates in 'yyyy-MM-dd' format
                DateTime? startDate = null;
                DateTime? endDate = null;

                if (args.Length >= 2)
                {
                    if (DateTime.TryParseExact(args[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var s)
                        && DateTime.TryParseExact(args[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var e))
                    {
                        startDate = s;
                        endDate = e;
                    }
                    else
                    {
                        Log.Warning("Invalid date arguments supplied. Expected format: yyyy-MM-dd.");
                    }
                }

                var locations = Enumerable.Empty<Location>();
                if (startDate.HasValue && endDate.HasValue)
                {
                    locations = await locationDbService.RunDatabaseOperations(startDate.Value, endDate.Value);
                }
                else
                {
                    startDate = DateTime.Parse("2000-01-01");
                    endDate = DateTime.Parse("3000-12-31");
                    locations = await locationDbService.RunDatabaseOperations(startDate.Value, endDate.Value);
                }

                await kmlService.GenerateKmlFileAsync(locations, startDate.Value, endDate.Value);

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
