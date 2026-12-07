using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.AccessModifiers
{
    internal class Employee
    {
        public string Name = "Hardik";

        private decimal Salary = 50000;

        protected string Department = "Development";

        internal string Company = "RKIT";

        protected internal string CurrentProject = "Expense Reimbursement Management";

        private protected string EmployeeCode = "EMP001";

        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("===== Employee Details =====");

            Console.WriteLine($"Name : {Name}");
            Console.WriteLine($"Salary : {Salary}");
            Console.WriteLine($"Department : {Department}");
            Console.WriteLine($"Company : {Company}");
            Console.WriteLine($"Project : {CurrentProject}");
            Console.WriteLine($"Employee Code : {EmployeeCode}");
        }

    }
}
