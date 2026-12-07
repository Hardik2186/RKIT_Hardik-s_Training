using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web.Http;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/claim")]
    public class ClaimController : ApiController
    {
        private readonly ClaimHandler claimHandler = new ClaimHandler();
        private readonly ClaimSubmitHandler claimSubmitHandler = new ClaimSubmitHandler();
        private readonly HRApprovalHandler hrApprovalHandler = new HRApprovalHandler();
        private readonly AccountantApprovalHandler accountantApprovalHandler = new AccountantApprovalHandler();

        /// <summary>
        /// Creates a new expense claim.
        /// </summary>
        /// <param name="request">Claim request.</param>
        /// <returns>Response with the new claim ID.</returns>
        [HttpPost]
        [Route("add")]
        public Response AddClaim(ClaimRequest request)
        {
            ClaimsPrincipal user = RequestContext.Principal as ClaimsPrincipal;

            int userId = int.Parse(user.FindFirst("userId").Value);

            ExpenseClaims claim = claimHandler.Presave(request, userId);

            Response validation = claimHandler.ValidationOnSave(claim);

            if (!validation.success)
                return validation;

            int claimId = claimHandler.Save(claim);

            return new Response
            {
                success = true,
                message = "Claim created successfully.",
                data = new
                {
                    claimId = claimId
                }
            };
        }

        /// <summary>
        /// Gets claims created by the logged-in user.
        /// </summary>
        /// <returns>Response containing the user's claims.</returns>
        [HttpGet]
        [Route("my-claims")]
        public Response GetMyClaims()
        {
            ClaimsPrincipal principal = RequestContext.Principal as ClaimsPrincipal;

            Claim claim = principal.Claims.FirstOrDefault(c => c.Type == "userId");

            if (claim == null)
            {
                return new Response
                {
                    success = false,
                    message = "User ID claim not found."
                };
            }

            int userId = int.Parse(claim.Value);

            List<ClaimResponse> claims = claimHandler.GetMyClaims(userId);

            return new Response
            {
                success = true,
                message = "Claims fetched successfully.",
                data = claims
            };
        }

        /// <summary>
        /// Submits a claim for HR approval.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <returns>Submission response.</returns>
        [HttpPost]
        [Route("submit/{claimId}")]
        public Response SubmitClaim(int claimId)
        {
            ClaimsPrincipal principal = RequestContext.Principal as ClaimsPrincipal;

            Claim claim = principal.Claims.FirstOrDefault(c => c.Type == "userId");

            if (claim == null)
            {
                return new Response
                {
                    success = false,
                    message = "User ID claim not found."
                };
            }

            int userId = int.Parse(claim.Value);

            ExpenseClaims claimData = claimSubmitHandler.Presave(claimId, userId);

            Response validation = claimSubmitHandler.ValidationOnSave(claimData);

            if (!validation.success)
                return validation;

            bool saved = claimSubmitHandler.Save(claimId);

            if (!saved)
            {
                return new Response
                {
                    success = false,
                    message = "Claim could not be submitted."
                };
            }

            return new Response
            {
                success = true,
                message = "Claim submitted successfully."
            };
        }

        /// <summary>
        /// Gets claims pending HR approval.
        /// </summary>
        /// <returns>Response containing pending claims.</returns>
        [HttpGet]
        [Route("pending-hr")]
        [RoleAuthorize(UserRoles.HR)]
        public Response GetPendingHRClaims()
        {
            List<ClaimResponse> claims = hrApprovalHandler.GetPendingHRClaims();

            return new Response
            {
                success = true,
                message = "Pending HR claims fetched successfully.",
                data = claims
            };
        }

        /// <summary>
        /// Approves or rejects a claim at HR level.
        /// </summary>
        /// <param name="request">Approval request.</param>
        /// <returns>Approval response.</returns>
        [HttpPost]
        [Route("hr-approval")]
        [RoleAuthorize(UserRoles.HR)]
        public Response HRApproval(ClaimApprovalRequest request)
        {
            ClaimsPrincipal principal = RequestContext.Principal as ClaimsPrincipal;

            Claim userClaim = principal.Claims.FirstOrDefault(c => c.Type == "userId");

            int approverId = int.Parse(userClaim.Value);

            Response validation = accountantApprovalHandler.ValidationOnSave(request.claimId,request.approve,request.remarks);

            if (!validation.success)
                return validation;


            validation = hrApprovalHandler.ValidationOnSave(request.claimId, approverId);

            if (!validation.success)
                return validation;

            bool result = hrApprovalHandler.Save(request.claimId,approverId,request.approve,request.remarks);

            if (!result)
            {
                return new Response
                {
                    success = false,
                    message = "Claim is not pending HR approval or does not exist."
                };
            }

            return new Response
            {
                success = true,
                message = request.approve ? "Claim approved by HR." : "Claim rejected by HR."
            };
        }

        /// <summary>
        /// Gets claims pending Accounts approval.
        /// </summary>
        /// <returns>Response containing pending claims.</returns>
        [HttpGet]
        [Route("pending-accounts")]
        [RoleAuthorize(UserRoles.Accountant)]
        public Response GetPendingAccountsClaims()
        {
            List<ClaimResponse> claims = accountantApprovalHandler.GetPendingAccountsClaims();

            return new Response
            {
                success = true,
                message = "Pending accounts claims fetched successfully.",
                data = claims
            };
        }

        /// <summary>
        /// Approves or rejects a claim at Accounts level.
        /// </summary>
        /// <param name="request">Approval request.</param>
        /// <returns>Approval response.</returns>
        [HttpPost]
        [Route("accounts-approval")]
        [RoleAuthorize(UserRoles.Accountant)]
        public Response AccountsApproval(ClaimApprovalRequest request)
        {
            ClaimsPrincipal principal = RequestContext.Principal as ClaimsPrincipal;

            Claim userClaim = principal.Claims.FirstOrDefault(c => c.Type == "userId");

            int approverId = int.Parse(userClaim.Value);

            Response validation = accountantApprovalHandler.ValidationOnSave(request.claimId, request.approve,request.remarks);

            if (!validation.success)
                return validation;

            bool result = accountantApprovalHandler.Save(request.claimId,approverId,request.approve,request.remarks);

            if (!result)
            {
                return new Response
                {
                    success = false,
                    message = "Claim is not pending accounts approval or does not exist."
                };
            }

            return new Response
            {
                success = true,
                message = request.approve ? "Claim approved by Accounts." : "Claim rejected by Accounts."
            };
        }

        /// <summary>
        /// Gets a claim by ID.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <returns>Response containing the claim.</returns>
        [HttpGet]
        [Route("{claimId}")]
        public Response GetClaimById(int claimId)
        {
            if (claimId <= 0)
            {
                return new Response
                {
                    success = false,
                    message = "Invalid claim ID."
                };
            }

            ClaimResponse claim = claimHandler.GetClaimById(claimId);

            if (claim == null)
            {
                return new Response
                {
                    success = false,
                    message = "Claim not found."
                };
            }

            return new Response
            {
                success = true,
                message = "Claim fetched successfully.",
                data = claim
            };
        }
    }
}