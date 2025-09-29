using System.Data.SqlClient;

namespace CollegeComplaintsSystem
{
    public static class DBConnection
    {
        // This is the connection string.
        // Make sure 'localhost\SQLEXPRESS' is correct for your PC.
        // Make sure 'ComplaintDB' is your correct database name.
        private static readonly string connectionString = @"Server=localhost\SQLEXPRESS;Database=ComplaintDB;Integrated Security=True;";

        /// <summary>
        /// Provides a new, open connection to the database.
        /// </summary>
        /// <returns>An open SqlConnection object.</returns>
        public static SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }
    }
}