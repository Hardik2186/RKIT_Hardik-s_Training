using MySql.Data.MySqlClient;

namespace ExpenseReimbursementSystem.Database
{
    public class DbConnectionFactory
    {
        private readonly string connectionString = "server=127.0.0.1;database=ExpenseDb;user=Admin;password=gs@123;";

        /// <summary>
        /// Creates and returns a MySQL database connection using the configured connection string.
        /// </summary>
        /// <returns>
        /// A configured to connect to the MySQL database.
        /// </returns>
        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}