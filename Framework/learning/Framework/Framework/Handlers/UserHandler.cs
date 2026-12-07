using Framework.Models.POCO;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace Framework.Handlers
{
    /// <summary>
    /// Handles operations related to users.
    /// </summary>
    public class UserHandler
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["ExpenseDb"].ConnectionString;

        /// <summary>
        /// Retrieves a user from the database using the specified user ID.
        /// </summary>
        /// <param name="userId">The unique ID of the user to retrieve.</param>
        /// <returns>
        /// The user details if a matching user is found; otherwise, null.
        /// </returns>
        public Users GetUserByUserId(int userId)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT * 
                                FROM Users
                                WHERE userId = @userId";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@userId", userId);

                MySqlDataReader reader = command.ExecuteReader();

                if (!reader.Read())
                {
                    Console.WriteLine("User not found...");
                    return null;
                }



                return new Users
                {
                    userId = Convert.ToInt32(reader["userId"]),
                    userName = reader["userName"].ToString(),
                    email = reader["email"].ToString(),
                    passwordHash = reader["passwordHash"].ToString(),
                    department = reader["department"].ToString(),
                    managerId = reader["managerId"] == DBNull.Value? (int?)null : Convert.ToInt32(reader["managerId"]),
                    roleId = Convert.ToInt32(reader["roleId"]),
                    isActive = Convert.ToBoolean(reader["isActive"]),
                    createdDate = Convert.ToDateTime(reader["createdDate"])
                };
            }
        }
    }
}