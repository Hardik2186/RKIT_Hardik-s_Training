using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class Users
    {
        [AutoIncrement]
        [PrimaryKey]
        public int userId { get; set; }

        public string userName { get; set; }
        public string email { get; set; }
        public string passwordHash { get; set; }
        public string department { get; set; }

        public int? managerId { get; set; }
        public int roleId { get; set; }

        public bool isActive { get; set; } = true;
        public DateTime createdDate { get; set; }
    }
}