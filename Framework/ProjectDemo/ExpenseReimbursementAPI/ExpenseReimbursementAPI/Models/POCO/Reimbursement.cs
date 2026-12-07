using ExpenseReimbursementAPI.Models.ENUM;
using System;

namespace ExpenseReimbursementAPI.Models.POCO
{
    public class Reimbursement
    {
        public int reimbursementId { get; set; }
        public int claimId { get; set; }
        public DateTime? paymentDate { get; set; }
        public string paymentReference { get; set; }
        public ReimbursementStatus currentStatus { get; set; }
    }
}