using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.LINQ
{
    public class LinqListAdvanced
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

            decimal totalSalary = employees.Sum(e => e.Salary);
            decimal averageSalary = employees.Average(e => e.Salary);
            decimal minimumSalary = employees.Min(e => e.Salary);
            decimal maximumSalary = employees.Max(e => e.Salary);

            var departments = employees
                .Select(e => e.Department)
                .Distinct()
                .ToList();

            bool hasIT = departments.Contains("IT");

            // Group employees by department
            var groups = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    TotalSalary = g.Sum(e => e.Salary)
                })
                .ToList();

            //some- subquery atleast give one value andouter query also satisfy one of value of subquery
            //in Linq there is nothing called Some().

            // Get one employee from each department
            List<Employee> uniqueDepartments = employees
                .DistinctBy(e => e.Department)
                .ToList();

            List<int> first = new List<int> { 1, 2, 3 };
            List<int> second = new List<int> { 3, 4, 5 };

            List<int> union = first.Union(second).ToList();
            List<int> intersect = first.Intersect(second).ToList(); 
            List<int> except = first.Except(second).ToList();  //  first values that are not in second list
            List<int> concat = first.Concat(second).ToList();  // it store duplicate value also

            // Convert employees into a dictionary
            Dictionary<int,Employee> employeeDictionary = employees.ToDictionary(e => e.Id);

            Console.WriteLine($"Total Salary: {totalSalary}");
            Console.WriteLine($"Average Salary: {averageSalary}");
            Console.WriteLine($"Minimum Salary: {minimumSalary}");
            Console.WriteLine($"Maximum Salary: {maximumSalary}");
            Console.WriteLine($"Has IT Department: {hasIT}");

            Console.WriteLine("\nDepartment Summary:");

            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Department}: {group.Count} employees, Total Salary: {group.TotalSalary}");
            }

            Console.WriteLine("\nDictionary Lookup:");
            Console.WriteLine(employeeDictionary[1].Name);
        }
    }
}