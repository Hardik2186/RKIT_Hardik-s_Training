namespace ExpenseReimbursementAPI.Models.POCO
{
    public class Budgets
    {
        public int budgetId { get; set; }
        public int eventId { get; set; }
        public int categoryId { get; set; }
        public decimal budgetAmount { get; set; }
    }
}