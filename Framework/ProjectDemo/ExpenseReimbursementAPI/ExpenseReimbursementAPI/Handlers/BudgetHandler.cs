using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Handlers
{
    public class BudgetHandler
    {
        /// <summary>
        /// Creates a budget from the request.
        /// </summary>
        /// <param name="request">Budget request.</param>
        /// <returns>Budget object.</returns>
        public Budgets Presave(BudgetRequest request)
        {
            return new Budgets
            {
                eventId = request.eventId,
                categoryId = request.categoryId,
                budgetAmount = request.budgetAmount
            };
        }

        /// <summary>
        /// Validates a budget before saving.
        /// </summary>
        /// <param name="budget">Budget to validate.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(Budgets budget)
        {
            if (budget.eventId <= 0 || budget.categoryId <= 0)
            {
                return new Response
                {
                    success = false,
                    message = "Invalid event or category."
                };
            }

            if (budget.budgetAmount <= 0)
            {
                return new Response
                {
                    success = false,
                    message = "Budget amount must be greater than zero."
                };
            }

            if (BudgetDB.BudgetExists(budget.eventId, budget.categoryId))
            {
                return new Response
                {
                    success = false,
                    message = "Budget already exists for this event and category."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Saves a budget.
        /// </summary>
        /// <param name="budget">Budget to save.</param>
        /// <returns>New budget ID.</returns>
        public int Save(Budgets budget)
        {
            return BudgetDB.AddBudget(budget);
        }

        /// <summary>
        /// Gets budgets for an event.
        /// </summary>
        /// <param name="eventId">Event ID.</param>
        /// <returns>List of budgets.</returns>
        public List<Budgets> GetEventBudgets(int eventId)
        {
            return BudgetDB.GetEventBudgets(eventId);
        }
    }
}