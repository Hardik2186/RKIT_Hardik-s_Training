using MySql.Data.MySqlClient;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles viewing details of the current user's expense claims.
    /// </summary>
    internal class ViewClaims
    {
        /// <summary>
        /// Prompts for a claim ID and displays its details if it belongs to the current user.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____VIEW CLAIM DETAILS____");
            Console.WriteLine();

            Console.Write("Claim Id : ");
            int claimId = Convert.ToInt32(Console.ReadLine());

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();

            string query = @"
                SELECT
                    claimId,
                    userId,
                    eventId,
                    categoryId,
                    amount,
                    expenseDate,
                    currentStatus,
                    createdDate
                FROM ExpenseClaims
                WHERE claimId = @claimId
                AND userId = @userId";

            using MySqlCommand command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@claimId", claimId);

            command.Parameters.AddWithValue("@userId", CurrentUser.user.userId);

            connection.Open();

            using MySqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine();
                Console.WriteLine("Claim not found.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Claim Details");
            Console.WriteLine("-------------");

            Console.WriteLine("Claim Id      : " + reader["claimId"]);

            Console.WriteLine("User Id       : " + reader["userId"]);

            Console.WriteLine("Event Id      : " + reader["eventId"]);

            Console.WriteLine("Category Id   : " + reader["categoryId"]);

            Console.WriteLine("Amount        : " + reader["amount"]);

            Console.WriteLine("Expense Date  : " + Convert.ToDateTime(reader["expenseDate"]).ToString("dd-MM-yyyy"));

            Console.WriteLine("Status        : " + reader["currentStatus"]);

            Console.WriteLine("Created Date  : " + Convert.ToDateTime(reader["createdDate"]));
        }
    }
}