using MySql.Data.MySqlClient;
using ExpenseReimbursementAPI.Models.POCO;

namespace ExpenseReimbursementAPI.Database
{
    public static class GetUserDB
    {
        /// <summary>
        /// Find user by UserID
        /// </summary>
        /// <param name="userId">userID for finding User</param>
        /// <returns>return user</returns>
        public static Users GetUserById(int userId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT userId, userName, email, passwordHash,
                           department, managerId, roleId, isActive, createdDate
                    FROM Users
                    WHERE userId = @userId
                      AND isActive = 1";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);

                    using (MySqlDataReader reader = command.ExecuteReader()) // it give object type value
                    {
                        if (!reader.Read())
                            return null;

                        return new Users
                        {
                            userId = reader.GetInt32("userId"),
                            userName = reader.GetString("userName"),
                            email = reader.GetString("email"),
                            passwordHash = reader.GetString("passwordHash"),
                            department = reader.GetString("department"),
                            managerId = reader.IsDBNull(reader.GetOrdinal("managerId")) // find it by index
                                ? (int?)null
                                : reader.GetInt32("managerId"),
                            roleId = reader.GetInt32("roleId"),
                            isActive = reader.GetBoolean("isActive"),
                            createdDate = reader.GetDateTime("createdDate")
                        };

                    }
                }
            }
        }
    }
}