using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.CRUD.Entity
{
    internal class EmployeeData
    {
        [Column("EmployeeID")]
        public int employeeID { get; set; }

        [Column("EmployeeName")]
        public string employeeName { get; set; }

        [Column("Email")]
        public string email { get; set; }

        [Column("Salary")]
        public decimal salary { get; set; }


    }
}
