using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class Roles
    {
        [AutoIncrement]
        [PrimaryKey]
        public int roleId { get; set; }

        public string roleName { get; set; }
    }
}