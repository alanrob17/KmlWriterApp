using KmlWriterApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KmlWriterApp.Repositories
{
    public interface ILocationRepository
    {
        Task<IEnumerable<Location>> GetLocationsAsync(DateTime? startDate, DateTime? endDate);
    }
}
