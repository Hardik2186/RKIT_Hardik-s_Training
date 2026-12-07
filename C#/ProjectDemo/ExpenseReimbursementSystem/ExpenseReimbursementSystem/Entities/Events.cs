using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class Events
    {
        [AutoIncrement]
        [PrimaryKey]
        public int eventId { get; set; }

        public int createdByUserId { get; set; }

        public string eventName { get; set; }
        public string location { get; set; }

        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
    }
}