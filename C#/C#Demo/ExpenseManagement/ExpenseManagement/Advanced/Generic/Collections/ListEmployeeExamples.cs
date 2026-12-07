using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class ListEmployeeExamples
    {
        public void Run()
        {
            List<Employees> employees = new List<Employees>();

            employees.Add(new Employees { id = 101, name = "Hardik" });
            employees.Add(new Employees { id = 102, name = "Rahul" });
            employees.Add(new Employees { id = 103, name = "Jay" });

            //find employee by their id
            Employees? employeeById =employees.Find(employee => employee.id == 102);

            if (employeeById != null)
            {
                Console.WriteLine($"Employee: {employeeById.id} - {employeeById.name}");
            }

            //update the name of employee
            Employees? employeeToUpdate =employees.Find(employee => employee.id == 103);

            if (employeeToUpdate != null)
            {
                employeeToUpdate.name = "Jay Patel";
            }

            //delete employee from list
            Employees? employeeToRemove =employees.Find(employee => employee.id == 101);

            if (employeeToRemove != null)
            {
                employees.Remove(employeeToRemove);
            }

            //show all employee of list
            Console.WriteLine("\nEmployees:");

            foreach (Employees employee in employees)
            {
                Console.WriteLine($"{employee.id} - {employee.name}");
            }
        }
    }
}
