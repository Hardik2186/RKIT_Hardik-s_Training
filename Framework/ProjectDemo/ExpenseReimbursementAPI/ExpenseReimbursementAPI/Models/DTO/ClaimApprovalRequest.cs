namespace ExpenseReimbursementAPI.Models.DTO
{
    public class ClaimApprovalRequest
    {
        public int claimId { get; set; }
        public bool approve { get; set; }
        public string remarks { get; set; }
    }
}