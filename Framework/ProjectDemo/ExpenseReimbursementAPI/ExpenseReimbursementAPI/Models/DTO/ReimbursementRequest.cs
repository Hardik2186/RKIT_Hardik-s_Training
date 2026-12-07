namespace ExpenseReimbursementAPI.Models.DTO
{
    public class ReimbursementRequest
    {
        public int claimId { get; set; }
        public string paymentReference { get; set; }
    }
}