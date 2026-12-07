using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExpenseReimbursementAPI.Models.DTO
{
    public class EmployeeRequest
    {
        public string userName { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string department { get; set; }
        public int? managerId { get; set; }
        public int roleId { get; set; }
    }
}