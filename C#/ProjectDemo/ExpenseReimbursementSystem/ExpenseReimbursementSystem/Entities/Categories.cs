using ServiceStack.DataAnnotations;

namespace ExpenseReimbursementSystem.Entities
{
    public class Categories
    {
        [AutoIncrement]
        [PrimaryKey]
        public int categoryId { get; set; }

        public string categoryName { get; set; }
    }
}