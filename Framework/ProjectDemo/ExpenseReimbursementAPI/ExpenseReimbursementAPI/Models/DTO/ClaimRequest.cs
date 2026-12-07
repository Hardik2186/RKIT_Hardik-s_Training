using System;

namespace ExpenseReimbursementAPI.Models.DTO
{
    public class ClaimRequest
    {
        public int eventId { get; set; }
        public int categoryId { get; set; }
        public decimal amount { get; set; }
        public DateTime expenseDate { get; set; }
    }
}