using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM.Entities
{
    internal class User
    {
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int? ManagerID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public Role Role { get; set; }
        
    }
}
