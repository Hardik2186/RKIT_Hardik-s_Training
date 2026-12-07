using System;

namespace ExpenseReimbursementAPI.Models.POCO
{
    public class Attachments
    {
        public int attachmentId { get; set; }
        public int claimId { get; set; }
        public string fileName { get; set; }
        public string filePath { get; set; }
        public DateTime uploadDate { get; set; }
    }
}