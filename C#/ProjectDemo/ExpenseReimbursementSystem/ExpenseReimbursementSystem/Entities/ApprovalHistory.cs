using ExpenseReimbursementSystem.Enums;
using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class ApprovalHistory
    {
        [AutoIncrement]
        [PrimaryKey]
        public int approvalId { get; set; }

        public int claimId { get; set; }
        public int approverId { get; set; }

        public ApprovalLevel approvalLevel { get; set; }
        public ApprovalStatus approvalStatus { get; set; }

        public string remarks { get; set; }

        public DateTime approvedDate { get; set; }
    }
}