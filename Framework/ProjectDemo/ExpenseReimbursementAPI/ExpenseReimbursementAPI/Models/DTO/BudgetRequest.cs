namespace ExpenseReimbursementAPI.Models.DTO
{
    public class BudgetRequest
    {
        public int eventId { get; set; }
        public int categoryId { get; set; }
        public decimal budgetAmount { get; set; }
    }
}