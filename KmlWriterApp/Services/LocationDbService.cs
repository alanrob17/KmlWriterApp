using KmlWriterApp.Models;
using KmlWriterApp.Repositories;
using KmlWriterApp.Services.Output;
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

        public async Task<IEnumerable<Location>> RunDatabaseOperations()
        {
            var locations = await GetAllLocationsAsync();
            return locations;
        }

        public async Task<IEnumerable<Location>> GetAllLocationsAsync()
        {
            return await _repository.GetLocationsAsync();
        }
    }
}
