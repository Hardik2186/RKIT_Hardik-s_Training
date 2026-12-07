using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.LINQ
{
    public class LinqJoinAndGroup
    {
        /// <summary>
        /// Demonstrates LINQ Join, GroupBy, and SelectMany operations using related collections.
        /// </summary>
        public void Run()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Hardik", Department = "IT", Salary = 60000 },
                new Employee { Id = 2, Name = "Rahul", Department = "HR", Salary = 45000 },
                new Employee { Id = 3, Name = "Amit", Department = "IT", Salary = 75000 }
            };

            List<Department> departments = new List<Department>
            {
                new Department { Id = 1, Name = "IT" },
                new Department { Id = 2, Name = "HR" }
            };

            // Join employees with departments
            Dictionary<string,string> joined = employees
                .Join(
                    departments,
                    employee => employee.Department,
                    department => department.Name,
                    (employee, department) => new
                    {
                        EmployeeName = employee.Name,
                        DepartmentName = department.Name
                    })
                .ToDictionary(e => e.EmployeeName,e=>e.DepartmentName);

            Console.WriteLine("Joined Data:");

            foreach (var item in joined)
            {
                Console.WriteLine($"{item.Key} - {item.Value}");
            }

            // Group employees by department

            Dictionary<string,List<Employee>> grouped = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Employees = g.ToList()
                })
                .ToDictionary(e=>e.Department,e=>e.Employees);

            Console.WriteLine("\nGrouped Employees:");

            foreach (var group in grouped)
            {
                Console.WriteLine(group.Key);

                foreach (var employee in group.Value)
                {
                    Console.WriteLine($" |-{employee.Name}");
                }
            }

            List<EmployeeSkills> employeeSkills = new List<EmployeeSkills>
            {
                new EmployeeSkills
                {
                    Name = "Hardik",
                    Skills = new List<string> { "C#", "SQL" }
                },
                new EmployeeSkills
                {
                    Name = "Rahul",
                    Skills = new List<string> { "Java", "React" }
                }
            };

            // Flatten multiple skill lists into one list
            List<string> allSkills = employeeSkills
                .SelectMany(e => e.Skills)
                .ToList();

            Console.WriteLine("\nAll Skills:");

            foreach (var skill in allSkills)
            {
                Console.WriteLine(skill);
            }
        }
    }

    /// <summary>
    /// Represents a department with an ID and name.
    /// </summary>
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    /// <summary>
    /// Represents an employee and their associated skills.
    /// </summary>
    public class EmployeeSkills
    {
        public string Name { get; set; }                    
        public List<string> Skills { get; set; }
    }
}