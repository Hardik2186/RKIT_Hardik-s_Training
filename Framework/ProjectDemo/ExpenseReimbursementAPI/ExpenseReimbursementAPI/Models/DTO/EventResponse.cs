using System;

namespace ExpenseReimbursementAPI.Models.DTO
{
    public class EventResponse
    {
        public int eventId { get; set; }
        public string eventName { get; set; }
        public string location { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
    }
}