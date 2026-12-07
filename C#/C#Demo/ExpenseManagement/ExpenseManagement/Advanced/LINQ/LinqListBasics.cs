using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.LINQ
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
    }

    public class LinqListBasics
    {
        public void Run()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Hardik", Department = "IT", Salary = 60000 },
                new Employee { Id = 2, Name = "Rahul", Department = "HR", Salary = 45000 },
                new Employee { Id = 3, Name = "Amit", Department = "IT", Salary = 75000 },
                new Employee { Id = 4, Name = "Jay", Department = "Finance", Salary = 55000 }
            };

            // Filter employees
            var filtered = employees
                .Where(e => e.Salary > 50000)
                .ToList();

            // Select only names
            var names = employees
                .Select(e => e.Name)
                .ToList();

            // Sort by salary
            var sorted = employees
                .OrderBy(e => e.Salary)
                .ToList();

            // Sort by department and then salary
            var multiSorted = employees
                .OrderBy(e=>e.Department)
                .ThenBy(e=>e.Salary)
                .ToList();

            Employee first = employees.First();
            Employee firstIT = employees.FirstOrDefault(e => e.Department == "IT");

            Employee last = employees.Last();
            Employee lastIT = employees.LastOrDefault(e => e.Department == "IT");

            bool anyHighSalary = employees.Any(e => e.Salary > 70000);
            bool allAbove30K = employees.All(e => e.Salary > 30000);

            int count = employees.Count();
            int highSalaryCount = employees.Count(e => e.Salary > 50000);

            var firstTwo = employees.Take(2).ToList();
            var afterTwo = employees.Skip(2).ToList();
        }
    }
}