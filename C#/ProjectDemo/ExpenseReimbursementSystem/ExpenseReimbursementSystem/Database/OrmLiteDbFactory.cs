using ServiceStack.OrmLite;

namespace ExpenseReimbursementSystem.Database
{
    public class OrmLiteDbFactory
    {
        private readonly string connectionString = "server=127.0.0.1;database=ExpenseDb;user=Admin;password=gs@123;";

        /// <summary>
        /// Creates and returns an OrmLite connection factory using the configured database connection string.
        /// </summary>
        /// <returns>
        /// An configured to connect to the MySQL database.
        /// </returns>
        public OrmLiteConnectionFactory GetFactory()
        {
            return new OrmLiteConnectionFactory(connectionString, MySqlDialect.Provider);
        }
    }
}