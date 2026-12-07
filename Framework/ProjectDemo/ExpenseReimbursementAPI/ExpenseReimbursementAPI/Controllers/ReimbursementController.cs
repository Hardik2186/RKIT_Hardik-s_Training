using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using ExpenseReimbursementAPI.Models.ENUM;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Routing;
using System.Linq;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/reimbursement")]
    public class ReimbursementController : ApiController
    {
        private readonly ReimbursementHandler reimbursementHandler = new ReimbursementHandler();

        /// <summary>
        /// Processes a reimbursement payment.
        /// </summary>
        /// <param name="request">Reimbursement request.</param>
        /// <returns>Payment response.</returns>
        [HttpPost]
        [Route("pay")]
        [RoleAuthorize(UserRoles.Accountant)]
        public Response MakePayment(ReimbursementRequest request)
        {
            Response validation = reimbursementHandler.ValidationOnSave(request);

            if (!validation.success)
                return validation;

            bool result = reimbursementHandler.Save(request);

            if (!result)
            {
                return new Response
                {
                    success = false,
                    message = "Reimbursement is not pending or claim is not pending accounts."
                };
            }

            return new Response
            {
                success = true,
                message = "Reimbursement paid successfully."
            };
        }

        /// <summary>
        /// Gets the reimbursement status for a claim.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <returns>Reimbursement status response.</returns>
        [HttpGet]
        [Route("status/{claimId}")]
        public Response GetStatus(int claimId)
        {
            ClaimsPrincipal principal = RequestContext.Principal as ClaimsPrincipal;

            Claim userClaim = principal.Claims.FirstOrDefault(c => c.Type == "userId");

            int userId = int.Parse(userClaim.Value);

            Reimbursement reimbursement = reimbursementHandler.GetStatus(claimId,userId);

            if (reimbursement == null)
            {
                return new Response
                {
                    success = false,
                    message = "Reimbursement not found."
                };
            }

            return new Response
            {
                success = true,
                message = "Reimbursement status fetched successfully.",
                data = reimbursement
            };
        }
    }   
}