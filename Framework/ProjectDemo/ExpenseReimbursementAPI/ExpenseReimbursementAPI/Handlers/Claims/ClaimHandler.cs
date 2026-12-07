using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using System;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Handlers
{
    public class ClaimHandler
    {
        /// <summary>
        /// Creates a claim from the request.
        /// </summary>
        /// <param name="request">Claim request.</param>
        /// <param name="userId">User ID.</param>
        /// <returns>Claim object.</returns>
        public ExpenseClaims Presave(ClaimRequest request, int userId)
        {
            return new ExpenseClaims
            {
                userId = userId,
                eventId = request.eventId,
                categoryId = request.categoryId,
                amount = request.amount,
                expenseDate = request.expenseDate,
                currentStatus = ClaimStatus.Draft,
                createdDate = DateTime.Now
            };
        }

        /// <summary>
        /// Validates a claim before saving.
        /// </summary>
        /// <param name="claim">Claim to validate.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(ExpenseClaims claim)
        {
            if (claim.amount <= 0)
            {
                return new Response
                {
                    success = false,
                    message = "Amount must be greater than zero."
                };
            }

            if (!ClaimDB.IsEmployeeAssignedToEvent(claim.userId, claim.eventId))
            {
                return new Response
                {
                    success = false,
                    message = "Employee is not assigned to this event."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Saves a claim.
        /// </summary>
        /// <param name="claim">Claim to save.</param>
        /// <returns>New claim ID.</returns>
        public int Save(ExpenseClaims claim)
        {
            return ClaimDB.AddClaim(claim);
        }

        /// <summary>
        /// Gets claims of a user.
        /// </summary>
        /// <param name="userId">User ID.</param>
        /// <returns>List of claims.</returns>
        public List<ClaimResponse> GetMyClaims(int userId)
        {
            return ClaimDB.GetMyClaims(userId);
        }

        /// <summary>
        /// Gets a claim by ID.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <returns>Claim response.</returns>
        public ClaimResponse GetClaimById(int claimId)
        {
            return ClaimDB.GetClaimById(claimId);
        }
    }
}