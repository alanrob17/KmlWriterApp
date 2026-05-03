using KmlWriterApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KmlWriterApp.Repositories
{
    public interface IKmlRepository
    {
        Task BuildKmlAsync(IEnumerable<Location> locations);
    }
}
