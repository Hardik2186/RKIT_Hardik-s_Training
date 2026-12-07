using ExpenseManagement.Advanced.CRUD.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.CRUD
{
    internal class CrudOperation
    {
        public void Run()
        {
            Console.WriteLine("Employee CRUD System : ");

            bool flag = true;

            while (flag)
            {
                Console.WriteLine();
                Console.WriteLine("1. Data Insertion");
                Console.WriteLine("2. Data Read");
                Console.WriteLine("3. Data Update");
                Console.WriteLine("4. Data Delete");
                Console.WriteLine("5. Exit");

                Console.Write("Enter Choice : ");
                int value = Convert.ToInt32(Console.ReadLine());

                switch (value)
                {
                    case 1:
                        Create();
                        break;
                    case 2:
                        Read();
                        break;
                    case 3:
                        Update();
                        break;
                    case 4:
                        Delete();
                        break;
                    default:
                        flag = false;
                        break;
                }

            }

        }
        public void Create()
        {
            using var context = new EmployeedbContext();

            Console.WriteLine("Enter new Employee Information:");
            Console.WriteLine("Employee ID : ");
            int employeeID = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Employee Name : ");
            string employeeName = Console.ReadLine();

            Console.WriteLine("Employee Email : ");
            string email = Console.ReadLine();

            Console.WriteLine("Employee Salary : ");
            decimal salary = Convert.ToDecimal(Console.ReadLine());


            EmployeeData employee = new EmployeeData { 
                employeeID = employeeID,
                employeeName = employeeName,
                email = email,
                salary = salary
            };

            context.Add(employee);
            context.SaveChanges();

            Console.WriteLine("Inserted");
        }

        public void Read()
        {
            using var context = new EmployeedbContext();

            Console.WriteLine("Employee Data : ");

            foreach (var employee in context.employee.ToList())
            {
                Console.WriteLine(employee.employeeID + " -> " + employee.employeeName);
            }
        }
        public void Update()
        {
            using var context = new EmployeedbContext();

            Console.WriteLine("Enter Employee ID for Update : ");
            int employeeID = Convert.ToInt32(Console.ReadLine());

            var employee = context.employee.FirstOrDefault(e=>e.employeeID==employeeID);

            Console.Write("Employee new name : ");
            string employeeName = Console.ReadLine();
            employee.employeeName = employeeName;
            context.SaveChanges();
            Console.WriteLine("Updated");
        }

        public void Delete()
        {
            using var context = new EmployeedbContext();

            Console.WriteLine("Enter Employee ID for Delete : ");
            int employeeID = Convert.ToInt32(Console.ReadLine());

            var employee = context.employee.FirstOrDefault(e => e.employeeID == employeeID);

            if(employee != null)
            {
                context.employee.Remove(employee);
                context.SaveChanges();
            }

            Console.WriteLine("Deleted");
        }
    }
}
