using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExpenseReimbursementAPI.Handlers
{
    public class AccountantApprovalHandler
    {
        /// <summary>
        /// Validates an approval request.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <param name="approve">Approval decision.</param>
        /// <param name="remarks">Approval remarks.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(int claimId, bool approve, string remarks)
        {
            if (claimId <= 0)
            {
                return new Response
                {
                    success = false,
                    message = "Invalid claim ID."
                };
            }

            if (!approve && string.IsNullOrWhiteSpace(remarks))
            {
                return new Response
                {
                    success = false,
                    message = "Remarks are required when rejecting a claim."
                };
            }

            return new Response
            {
                success = true
            };
        }

        // <summary>
        /// Approves or rejects a claim at Accounts level.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <param name="approverId">Approver ID.</param>
        /// <param name="approve">Approval decision.</param>
        /// <param name="remarks">Approval remarks.</param>
        /// <returns>True if successful.</returns>
        public bool Save(int claimId, int approverId, bool approve, string remarks)
        {
            return ClaimDB.AccountsApproval(claimId, approverId, approve, remarks);
        }

        /// <summary>
        /// Gets claims pending Accounts approval.
        /// </summary>
        /// <returns>List of pending claims.</returns>
        public List<ClaimResponse> GetPendingAccountsClaims()
        {
            return ClaimDB.GetPendingAccountsClaims();
        }

    }
}