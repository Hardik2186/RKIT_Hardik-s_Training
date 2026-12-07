using System;

namespace ExpenseReimbursementAPI.Models.DTO
{
    public class EmployeeResponse
    {
        public int userId { get; set; }
        public string userName { get; set; }
        public string email { get; set; }
        public string department { get; set; }
        public int? managerId { get; set; }
        public int roleId { get; set; }
        public bool isActive { get; set; }
        public DateTime createdDate { get; set; }
    }
}