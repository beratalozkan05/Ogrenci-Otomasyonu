using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace OgrenciIsleriOtomasyonu
{
    public static class DatabaseHelper
    {
        public static NpgsqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["OgrenciDb"].ConnectionString;
            return new NpgsqlConnection(connStr);
        }
    }
}