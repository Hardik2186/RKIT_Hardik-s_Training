using System;
using ExpenseReimbursementAPI.Models.ENUM;
using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementAPI.Models.POCO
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
        public ClaimStatus currentStatus { get; set; }
        public DateTime createdDate { get; set; }
    }
}