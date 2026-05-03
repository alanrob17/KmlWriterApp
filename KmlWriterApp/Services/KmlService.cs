using KmlWriterApp.Models;
using KmlWriterApp.Repositories;
using KmlWriterApp.Services.Output;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace KmlWriterApp.Services
{
    public class KmlService
    {
        private readonly IOutputService _output;

        public KmlService(IOutputService output)
        {
            _output = output;
        }

        public async Task GenerateKmlFileAsync(IEnumerable<Location> locations)
        {
            foreach(var location in locations)
            {
                var country = location.Country ?? "Unknown";
                await _output.WriteLineAsync($"Id: {location.LocationId}, Country: {country} - {location.Latitude} - {location.Longitude}");
            }
        }
    }
}
