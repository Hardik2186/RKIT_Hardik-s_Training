using Framework.Database;
using Framework.Models.POCO;
using MySql.Data.MySqlClient;

namespace Framework.Handlers
{
    /// <summary>
    /// Handles operations related to expense claims.
    /// </summary>
    public class ClaimHandler
    {
        /// <summary>
        /// Tests the global exception handling by executing a database operation that may throw an exception.
        /// </summary>
        public void TestException()
        {
            using (MySqlConnection connection = new DbConnection().GetSqlConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Claims";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.ExecuteReader();
                }
            }
        }
    }
}