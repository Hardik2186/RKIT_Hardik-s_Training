using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class Attachments
    {
        [AutoIncrement]
        [PrimaryKey]
        public int attachmentId { get; set; }

        public int claimId { get; set; }

        public string fileName { get; set; }
        public string filePath { get; set; }

        public DateTime uploadDate { get; set; }
    }
}