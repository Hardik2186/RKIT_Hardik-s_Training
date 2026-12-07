using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using ExpenseReimbursementAPI.Models;


namespace ExpenseReimbursementAPI.Handlers
{
    public class ClaimSubmitHandler
    {
        /// <summary>
        /// Gets a claim for submission.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <param name="userId">User ID.</param>
        /// <returns>Claim object.</returns>
        public ExpenseClaims Presave(int claimId, int userId)
        {
            return ClaimDB.GetClaimById(claimId, userId);
        }

        /// <summary>
        /// Validates a claim before submission.
        /// </summary>
        /// <param name="claim">Claim to validate.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(ExpenseClaims claim)
        {
            if (claim == null)
            {
                return new Response
                {
                    success = false,
                    message = "Claim not found."
                };
            }

            if (claim.currentStatus != ClaimStatus.Draft)
            {
                return new Response
                {
                    success = false,
                    message = "Only draft claims can be submitted."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Submits a claim.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <returns>True if successful.</returns>
        public bool Save(int claimId)
        {
            return ClaimDB.SubmitClaim(claimId);
        }

    }
}