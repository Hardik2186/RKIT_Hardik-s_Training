using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using ServiceStack.OrmLite;
using System.Data;

namespace ExpenseReimbursementAPI.Handlers
{
    public class ReimbursementHandler
    {
        /// <summary>
        /// Validates a reimbursement request.
        /// </summary>
        /// <param name="request">Reimbursement request.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(ReimbursementRequest request)
        {
            if (request == null || request.claimId <= 0)
            {
                return new Response
                {
                    success = false,
                    message = "Invalid claim ID."
                };
            }

            if (string.IsNullOrWhiteSpace(request.paymentReference))
            {
                return new Response
                {
                    success = false,
                    message = "Payment reference is required."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Processes a reimbursement payment.
        /// </summary>
        /// <param name="request">Reimbursement request.</param>
        /// <returns>True if successful.</returns>
        public bool Save(ReimbursementRequest request)
        {
            return ReimbursementDB.MakePayment(request.claimId,request.paymentReference);
        }

        /// <summary>
        /// Gets the reimbursement status for a user's claim.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <param name="userId">User ID.</param>
        /// <returns>Reimbursement details.</returns>
        public Reimbursement GetStatus(int claimId,int userId)
        {
            using (IDbConnection db = DbConnection.GetOrmLiteFactory().Open())
            {
                ExpenseClaims claim = db.Single<ExpenseClaims>(c => c.claimId == claimId && c.userId == userId);

                if (claim == null)
                    return null;

                return db.Single<Reimbursement>(r => r.claimId == claimId);
            }
        }
    }
}