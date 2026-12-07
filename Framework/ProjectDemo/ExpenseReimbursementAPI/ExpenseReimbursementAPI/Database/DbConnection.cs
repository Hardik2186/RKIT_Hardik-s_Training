using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using System.Configuration;

namespace ExpenseReimbursementAPI.Database
{
    public static class DbConnection
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["ExpenseDb"].ConnectionString;

        /// <summary>
        /// Creates a MySQL connection for SQL-based database operations.
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        /// <summary>
        /// Creates an OrmLite connection for ORM-based database operations.
        /// </summary>
        public static OrmLiteConnectionFactory GetOrmLiteFactory()
        {
            return new OrmLiteConnectionFactory(connectionString, MySqlDialect.Provider);
        }
    }
}