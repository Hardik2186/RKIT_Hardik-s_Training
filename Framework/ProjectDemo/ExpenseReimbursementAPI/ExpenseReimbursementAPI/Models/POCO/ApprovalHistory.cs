using System;
using ExpenseReimbursementAPI.Models.ENUM;

namespace ExpenseReimbursementAPI.Models.POCO
{
    public class ApprovalHistory
    {
        public int approvalId { get; set; }
        public int claimId { get; set; }
        public int approverId { get; set; }
        public ApprovalLevel approvalLevel { get; set; }
        public ApprovalStatus approvalStatus { get; set; }
        public string remarks { get; set; }
        public DateTime approvedDate { get; set; }
    }
}