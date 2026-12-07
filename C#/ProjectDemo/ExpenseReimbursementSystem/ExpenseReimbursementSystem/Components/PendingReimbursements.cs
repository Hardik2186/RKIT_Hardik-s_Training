using MySql.Data.MySqlClient;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles displaying expense claims that are pending reimbursement.
    /// </summary>
    internal class PendingReimbursements
    {
        /// <summary>
        /// Retrieves and displays all expense claims that are pending reimbursement.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____PENDING REIMBURSEMENTS____");
            Console.WriteLine();

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();
            connection.Open();

            string query = @"
                SELECT
                    c.claimId,
                    c.userId,
                    u.userName,
                    c.eventId,
                    c.categoryId,
                    c.amount,
                    c.expenseDate
                FROM ExpenseClaims c
                INNER JOIN Users u
                    ON c.userId = u.userId
                WHERE c.currentStatus = 'PendingAccounts'
                ORDER BY c.claimId DESC";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader();

            //bool hasClaims = false;

            Console.WriteLine("Claim Id | UserId | Event | Category | Amount | Date");
            Console.WriteLine("---------------------------------------------------");

            if (!reader.Read())
            {
                Console.WriteLine("No pending reimbursements.");
                return;
            }

            while (reader.Read())
            {
                //hasClaims = true;

                Console.WriteLine(
                    $"{reader["claimId"]} | " +
                    $"{reader["userId"]} | " +
                    $"{reader["eventId"]} | " +
                    $"{reader["categoryId"]} | " +
                    $"{reader["amount"]} | " +
                    $"{Convert.ToDateTime(reader["expenseDate"]):dd-MM-yyyy}");
            }

            
        }
    }
}