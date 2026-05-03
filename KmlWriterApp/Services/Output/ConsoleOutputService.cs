using System;
using System.Collections.Generic;
using System.Text;

namespace KmlWriterApp.Services.Output
{
    public class ConsoleOutputService : IOutputService
    {
        public async Task WriteLineAsync(string message)
        {
            await Console.Out.WriteLineAsync(message);
        }

        public async Task WriteErrorAsync(string message)
        {
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            await Console.Out.WriteLineAsync(message);
            Console.ForegroundColor = originalColor;
        }
    }
}
