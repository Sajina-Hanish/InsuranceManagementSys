using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace insurance_util
{
    public class DBPropertyUtil
    {
        public static string GetConnectionString()
        {
            return "server=DESKTOP-SUC0FPC\\SQLEXPRESS;integrated security=true;trust server certificate=true;database=InsuranceDB";
        }

        public static SqlConnection AppConnection()
        {
            string connectionString = GetConnectionString();
            SqlConnection connection = new SqlConnection(connectionString);
            return connection;
        }
    }
}