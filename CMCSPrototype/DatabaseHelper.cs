using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;



namespace CMCSPrototype
{
    public class DatabaseHelper
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CMCS_DB"].ConnectionString;

        public void ExecuteNonQuery(string query, params (string, object)[] parameters)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(query, conn);
                foreach (var (key, value) in parameters)
                    cmd.Parameters.AddWithValue(key, value);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetDataTable(string query)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var da = new SqlDataAdapter(query, conn);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}


