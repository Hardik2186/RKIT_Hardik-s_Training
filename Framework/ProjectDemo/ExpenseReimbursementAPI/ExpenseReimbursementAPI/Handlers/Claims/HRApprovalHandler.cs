using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExpenseReimbursementAPI.Handlers
{
    public class HRApprovalHandler
    {
        /// <summary>
        /// Validates an HR approval.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <param name="approverId">Approver ID.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(int claimId, int approverId)
        {
            Users owner = ClaimDB.GetClaimOwner(claimId);

            if (owner == null)
            {
                return new Response
                {
                    success = false,
                    message = "Claim not found."
                };
            }

            // HR employee's claim can only be approved by Head HR
            if (owner.roleId == (int)UserRoles.HR)
            {
                Users approver = ClaimDB.GetUser(approverId);

                if (approver == null)
                {
                    return new Response
                    {
                        success = false,
                        message = "Approver not found."
                    };
                }

                if (approver.managerId != null)
                {
                    return new Response
                    {
                        success = false,
                        message = "Only Head HR can approve an HR employee claim."
                    };
                }
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Approves or rejects a claim at HR level.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <param name="approverId">Approver ID.</param>
        /// <param name="approve">Approval decision.</param>
        /// <param name="remarks">Approval remarks.</param>
        /// <returns>True if successful.</returns>
        public bool Save(int claimId, int approverId, bool approve, string remarks)
        {
            return ClaimDB.HRApproval(claimId, approverId, approve, remarks);
        }

        /// <summary>
        /// Gets claims pending HR approval.
        /// </summary>
        /// <returns>List of pending claims.</returns>
        public List<ClaimResponse> GetPendingHRClaims()
        {
            return ClaimDB.GetPendingHRClaims();
        }

    }
}