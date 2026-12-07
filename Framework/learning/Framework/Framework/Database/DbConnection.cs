using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using ServiceStack.OrmLite.MySql;
using ServiceStack.OrmLite;

namespace Framework.Database
{
    /// <summary>
    /// Provides methods for creating database connections.
    /// </summary>
    public class DbConnection
    {
        /// <summary>
        /// Gets the database connection string from the ExpenseDb
        /// connection string configured in web.config.
        /// </summary>
        private string connectionString = ConfigurationManager.ConnectionStrings["ExpenseDb"].ConnectionString;

        /// <summary>
        /// Creates and returns a new MySQL database connection.
        /// </summary>
        /// <returns>A new MySqlConnection instance.</returns>
        public MySqlConnection GetSqlConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public OrmLiteConnectionFactory GetOrmLiteConnection()
        {
            return new OrmLiteConnectionFactory(connectionString, MySqlDialect.Provider);
        }
    }
}