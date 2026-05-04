using KmlWriterApp.Models;
using KmlWriterApp.Repositories;
using KmlWriterApp.Services.Output;
using KmlWriterApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KmlWriterApp.Services
{
    public class LocationDbService
    {
        private readonly ILocationRepository _repository;
        private readonly IOutputService _output;

        public LocationDbService(ILocationRepository repository, IOutputService output)
        {
            _repository = repository;
            _output = output;
        }

        public async Task<IEnumerable<Location>> RunDatabaseOperations(DateTime? startDate, DateTime? endDate)
        {
            var locations = await GetAllLocationsAsync(startDate, endDate);
            return locations;
        }

        public async Task<IEnumerable<Location>> GetAllLocationsAsync(DateTime? startDate, DateTime? endDate)
        {
            return await _repository.GetLocationsAsync(startDate, endDate);
        }
    }
}
