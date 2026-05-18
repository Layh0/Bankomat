using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace practika.Helpers
{
    class DBHelper
    {
        private static string GetConnectionString()
        {
            return "Host=localhost;Port=5432;Database=dbup;Username=postgres;";
        }
        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(GetConnectionString());
        }
    }
}
