using ExpenseReimbursementSystem.Entities;
using ExpenseReimbursementSystem.Enums;
using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using System.Data;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles submitting draft expense claims for HR approval.
    /// </summary>
    internal class SubmitClaims
    {
        /// <summary>
        /// Retrieves the current user's draft claims and submits the selected claim for HR approval.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____SUBMIT CLAIM____");
            Console.WriteLine();

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();

            connection.Open();

            /*string selectQuery = @"
                SELECT claimId, eventId, categoryId, amount, expenseDate
                FROM ExpenseClaims
                WHERE userId = @userId
                AND currentStatus = 'Draft'";

            using MySqlCommand selectCommand =
                new MySqlCommand(selectQuery, connection);

            selectCommand.Parameters.AddWithValue("@userId", CurrentUser.user.userId);

            using MySqlDataReader reader = selectCommand.ExecuteReader();*/
            using IDbConnection db = AppServices.ormLiteDbFactory.Open();
            SqlExpression<ExpenseClaims> query = db.From<ExpenseClaims>()
                .Where(e => e.userId == CurrentUser.user.userId)
                .And(e => e.currentStatus == ClaimStatus.Draft);

            List<ExpenseClaims> claims = db.Select<ExpenseClaims>(query);

            //bool hasClaims = false;

            Console.WriteLine("Draft Claims");
            Console.WriteLine("------------");

            if (claims.Count == 0)
            {
                Console.WriteLine("No draft claims found.");
                return;
            }

            foreach (ExpenseClaims claim in claims)
            {
                //hasClaims = true;
                Console.WriteLine($"{claim.claimId} | {claim.eventId} | {claim.categoryId} | {claim.amount} | {claim.expenseDate}");
            }
            /*while (reader.Read())
            {
                hasClaims = true;

                Console.WriteLine(
                    $"Claim Id: {reader["claimId"]} | " +
                    $"Event Id: {reader["eventId"]} | " +
                    $"Category Id: {reader["categoryId"]} | " +
                    $"Amount: {reader["amount"]} | " +
                    $"Date: {reader["expenseDate"]}");
            }

            reader.Close();*/

            

            Console.WriteLine();
            Console.Write("Enter Claim Id : ");
            int claimId = Convert.ToInt32(Console.ReadLine());

            string updateQuery = @"
                UPDATE ExpenseClaims
                SET currentStatus = @currentStatus
                WHERE claimId = @claimId
                AND userId = @userId
                AND currentStatus = 'Draft'";

            using MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection);

            updateCommand.Parameters.AddWithValue("@currentStatus", ClaimStatus.PendingHR.ToString());

            updateCommand.Parameters.AddWithValue("@claimId", claimId);

            updateCommand.Parameters.AddWithValue("@userId", CurrentUser.user.userId);

            int rowsAffected = updateCommand.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Claim submitted successfully.");
                Console.WriteLine("Status : Pending HR");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Invalid Claim Id or claim is already submitted.");
            }
        }
    }
}