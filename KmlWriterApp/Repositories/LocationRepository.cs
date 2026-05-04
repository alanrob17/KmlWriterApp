using KmlWriterApp.Data.Interfaces;
using KmlWriterApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KmlWriterApp.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly IDataAccess _db;

        public LocationRepository(IDataAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Location>> GetLocationsAsync(DateTime? startDate, DateTime? endDate)
        {
            var sproc = "up_LocationSelectRange";

            return await _db.GetDataAsync<Location>(sproc, new { StartDate = startDate, EndDate = endDate });
        }
    }
}
