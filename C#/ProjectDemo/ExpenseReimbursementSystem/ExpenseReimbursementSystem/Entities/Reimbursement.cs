using ExpenseReimbursementSystem.Enums;
using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class Reimbursement
    {
        [AutoIncrement]
        [PrimaryKey]
        public int reimbursementId { get; set; }

        public int claimId { get; set; }

        public DateTime? paymentDate { get; set; }

        public string? paymentReference { get; set; }

        public ReimbursementStatus currentStatus { get; set; } = ReimbursementStatus.Pending;
    }
}