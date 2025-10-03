using Microsoft.Data.SqlClient;

namespace insurance_util
{
    public class DBConnUtil
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = DBPropertyUtil.GetConnectionString();
            return new SqlConnection(connectionString);
        }
    }
}