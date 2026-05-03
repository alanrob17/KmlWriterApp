using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace KmlWriterApp.Data.Interfaces
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
