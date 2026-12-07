using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class Budgets
    {
        [AutoIncrement]
        [PrimaryKey]
        public int budgetId { get; set; }

        public int eventId { get; set; }
        public int categoryId { get; set; }

        public decimal budgetAmount { get; set; }
    }
}