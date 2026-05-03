using System;
using System.Collections.Generic;
using System.Text;

namespace KmlWriterApp.Services.Output
{
    public interface IOutputService
    {
        Task WriteLineAsync(string message);
        Task WriteErrorAsync(string message);
    }
}
