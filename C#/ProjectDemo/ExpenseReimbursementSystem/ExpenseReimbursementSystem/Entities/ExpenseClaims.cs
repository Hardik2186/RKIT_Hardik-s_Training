using ExpenseReimbursementSystem.Enums;
using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class ExpenseClaims
    {
        [AutoIncrement]
        [PrimaryKey]
        public int claimId { get; set; }

        public int userId { get; set; }
        public int eventId { get; set; }
        public int categoryId { get; set; }

        public decimal amount { get; set; }

        public DateTime expenseDate { get; set; }

        //[IgnoreOnUpdate] - ormLite does not count it
        public ClaimStatus currentStatus { get; set; } = ClaimStatus.Draft;

        public DateTime createdDate { get; set; }
    }
}