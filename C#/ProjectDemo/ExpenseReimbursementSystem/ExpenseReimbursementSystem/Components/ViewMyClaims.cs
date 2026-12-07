using ExpenseReimbursementSystem.Entities;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using ServiceStack.OrmLite;
using System.Data;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles viewing expense claims belonging to the current user.
    /// </summary>
    internal class ViewMyClaims
    {
        /// <summary>
        /// Retrieves and displays all expense claims created by the current user.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____MY CLAIMS____");
            Console.WriteLine();

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();

            /*string query = @"
                SELECT
                    claimId,
                    eventId,
                    categoryId,
                    amount,
                    expenseDate,
                    currentStatus,
                    createdDate
                FROM ExpenseClaims
                WHERE userId = @userId
                ORDER BY claimId DESC";

            using MySqlCommand command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@userId", CurrentUser.user.userId);
*/
            connection.Open();

            using IDbConnection db = AppServices.ormLiteDbFactory.Open();

            SqlExpression<ExpenseClaims> query = db.From<ExpenseClaims>()
                .Where(e => e.userId == CurrentUser.user.userId)
                .OrderByDescending(e => e.claimId);

            List<ExpenseClaims> claims = db.Select<ExpenseClaims>(query);

            /*using MySqlDataReader reader = command.ExecuteReader();
*/
            //bool hasClaims = false;

            Console.WriteLine("ID | Event | Category | Amount | Expense Date | Status");

            Console.WriteLine(
                "------------------------------------------------------");

            if (claims.Count == 0)
            {
                Console.WriteLine("No claims found.");
                return;
            }
            foreach(ExpenseClaims claim in claims)
            {
                Console.WriteLine($"{claim.claimId} | {claim.eventId} | {claim.categoryId} | {claim.amount} | {claim.expenseDate} | {claim.currentStatus}");
            }

            /*while (reader.Read())
            {
                //hasClaims = true;

                Console.WriteLine(
                    $"{reader["claimId"]} | " +
                    $"{reader["eventId"]} | " +
                    $"{reader["categoryId"]} | " +
                    $"{reader["amount"]} | " +
                    $"{Convert.ToDateTime(reader["expenseDate"]):dd-MM-yyyy} | " +
                    $"{reader["currentStatus"]}");
            }*/

            
        }
    }
}