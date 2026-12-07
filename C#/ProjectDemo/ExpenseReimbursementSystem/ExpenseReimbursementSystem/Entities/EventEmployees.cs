using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class EventEmployees
    {
        [AutoIncrement]
        [PrimaryKey]
        public int eventEmployeeId { get; set; }

        public int eventId { get; set; }
        public int employeeId { get; set; }
    }
}