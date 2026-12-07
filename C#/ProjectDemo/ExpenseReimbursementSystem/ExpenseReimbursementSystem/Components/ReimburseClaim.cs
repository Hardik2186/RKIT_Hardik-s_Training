using ExpenseReimbursementSystem.Entities;
using ExpenseReimbursementSystem.Enums;
using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using System.Data;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles processing expense claims and recording their reimbursement details.
    /// </summary>
    internal class ReimburseClaim
    {
        /// <summary>
        /// Retrieves a pending claim, processes its reimbursement, updates its status,
        /// and records the payment details within a transaction.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____REIMBURSE CLAIM____");
            Console.WriteLine();

            Console.Write("Claim Id : ");
            int claimId = Convert.ToInt32(Console.ReadLine());

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();
            connection.Open();

            /*string checkQuery = @"
                 SELECT claimId, amount, currentStatus
                 FROM ExpenseClaims
                 WHERE claimId = @claimId
                 AND currentStatus = 'PendingAccounts'";*/
            using IDbConnection db = AppServices.ormLiteDbFactory.Open();

            SqlExpression<ExpenseClaims> checkQuery = db.From<ExpenseClaims>()
                .Where(e => e.claimId == claimId)
                .And(e => e.currentStatus == ClaimStatus.PendingAccounts);

            ExpenseClaims pendingClaim = db.Single<ExpenseClaims>(checkQuery);

            /*using MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection);
            checkCommand.Parameters.AddWithValue("@claimId", claimId);

            using MySqlDataReader reader = checkCommand.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Claim not found or not pending reimbursement.");
                return;
            }

            decimal amount = Convert.ToDecimal(reader["amount"]);*/
            if(pendingClaim == null)
            {
                Console.WriteLine("Claim not found or not pending reimbursement.");
                return;
            }
            decimal amount = pendingClaim.amount;
            Console.WriteLine("Claim Amount : " + amount);

            //reader.Close();

            Console.Write("Payment Date : ");
            DateTime paymentDate = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Payment Reference : ");
            string paymentReference = Console.ReadLine();

            MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string updateQuery = @"
                    UPDATE ExpenseClaims
                    SET currentStatus = 'Reimbursed'
                    WHERE claimId = @claimId
                    AND currentStatus = 'PendingAccounts'";

                using MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection, transaction);

                updateCommand.Parameters.AddWithValue("@claimId", claimId);

                int rowsAffected = updateCommand.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    transaction.Rollback();
                    Console.WriteLine("Claim was already processed.");
                    return;
                }

                string reimbursementQuery = @"
                    INSERT INTO Reimbursement
                    (
                        claimId,
                        paymentDate,
                        paymentReference,
                        currentStatus
                    )
                    VALUES
                    (
                        @claimId,
                        @paymentDate,
                        @paymentReference,
                        @currentStatus
                    )";

                using MySqlCommand reimbursementCommand = new MySqlCommand(reimbursementQuery, connection, transaction);

                reimbursementCommand.Parameters.AddWithValue("@claimId", claimId);
                reimbursementCommand.Parameters.AddWithValue("@paymentDate", paymentDate);
                reimbursementCommand.Parameters.AddWithValue("@paymentReference", paymentReference);
                reimbursementCommand.Parameters.AddWithValue("@currentStatus", ReimbursementStatus.Paid.ToString());

                reimbursementCommand.ExecuteNonQuery();

                transaction.Commit();

                Console.WriteLine();
                Console.WriteLine("Claim reimbursed successfully.");
                Console.WriteLine("Payment Status : Paid");
            }
            catch
            {
                transaction.Rollback();
                Console.WriteLine("Unable to reimburse claim.");
            }
        }
    }
}