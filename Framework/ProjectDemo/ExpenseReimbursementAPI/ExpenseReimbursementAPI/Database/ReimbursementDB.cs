using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using System;

namespace ExpenseReimbursementAPI.Database
{
    public static class ReimbursementDB
    {
        /// <summary>
        /// Processes the payment for a pending reimbursement and updates the related claim status.
        /// </summary>
        /// <param name="claimId">ID of the claim to be reimbursed.</param>
        /// <param name="paymentReference">Reference number or identifier for the payment.</param>
        /// <returns>True if the payment was successfully processed; otherwise, false.</returns>
        public static bool MakePayment(int claimId, string paymentReference)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string reimbursementQuery = @"
                                UPDATE Reimbursement
                                SET paymentDate = @paymentDate,
                                    paymentReference = @paymentReference,
                                    currentStatus = @currentStatus
                                WHERE claimId = @claimId
                                  AND currentStatus = @pending";

                        using (MySqlCommand command = new MySqlCommand(reimbursementQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@paymentDate",DateTime.Now);

                            command.Parameters.AddWithValue("@paymentReference",paymentReference);

                            command.Parameters.AddWithValue("@currentStatus",ReimbursementStatus.Paid.ToString());

                            command.Parameters.AddWithValue("@claimId",claimId);

                            command.Parameters.AddWithValue("@pending",ReimbursementStatus.Pending.ToString());

                            if (command.ExecuteNonQuery() == 0)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        string claimQuery = @"
                                UPDATE ExpenseClaims
                                SET currentStatus = @currentStatus
                                WHERE claimId = @claimId
                                  AND currentStatus = @pendingAccounts";

                        using (MySqlCommand command = new MySqlCommand(claimQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@currentStatus",ClaimStatus.Reimbursed.ToString());

                            command.Parameters.AddWithValue("@claimId",claimId);

                            command.Parameters.AddWithValue("@pendingAccounts",ClaimStatus.PendingAccounts.ToString());

                            if (command.ExecuteNonQuery() == 0)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

    }
}