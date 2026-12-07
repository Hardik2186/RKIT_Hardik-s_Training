using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.ENUM;
using System.Web.Http;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/budget")]
    public class BudgetController : ApiController
    {
        private readonly BudgetHandler budgetHandler = new BudgetHandler();

        /// <summary>
        /// Adds a budget for an event.
        /// </summary>
        /// <param name="request">Budget request.</param>
        /// <returns>Response with the new budget ID.</returns>
        [HttpPost]
        [Route("add")]
        [RoleAuthorize(UserRoles.HR)]
        public Response AddBudget(BudgetRequest request)
        {
            var budget = budgetHandler.Presave(request);

            var validation =
                budgetHandler.ValidationOnSave(budget);

            if (!validation.success)
                return validation;

            int budgetId =
                budgetHandler.Save(budget);

            return new Response
            {
                success = true,
                message = "Budget created successfully.",
                data = new
                {
                    budgetId = budgetId
                }
            };
        }

        /// <summary>
        /// Gets budgets for an event.
        /// </summary>
        /// <param name="eventId">Event ID.</param>
        /// <returns>Response containing the event budgets.</returns>
        [HttpGet]
        [Route("event/{eventId}")]
        public Response GetEventBudgets(int eventId)
        {
            var budgets =
                budgetHandler.GetEventBudgets(eventId);

            return new Response
            {
                success = true,
                message = "Event budgets fetched successfully.",
                data = budgets
            };
        }
    }
}