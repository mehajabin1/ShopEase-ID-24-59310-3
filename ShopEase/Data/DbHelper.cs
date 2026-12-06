using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ShopEase.Data
{
    /// <summary>
    /// The ONLY class that knows how to talk to SQL Server.
    /// Forms never create SqlConnection objects themselves.
    /// </summary>
    public static class DbHelper
    {
        // Read once from App.config (<connectionStrings> section)
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ShopEaseDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // SELECT with many rows -> DataTable (for a DataGridView / ComboBox)
        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
                return table;
            }
        }

        // INSERT / UPDATE / DELETE -> number of rows affected
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // SELECT that returns ONE value (COUNT, SUM, SCOPE_IDENTITY ...)
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
