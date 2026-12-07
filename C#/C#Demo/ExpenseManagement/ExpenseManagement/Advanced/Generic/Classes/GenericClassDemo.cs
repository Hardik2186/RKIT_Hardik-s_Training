using System;

namespace ExpenseManagement.Advanced.Generic.Classes
{
    public class GenericClassDemo
    {
        public void Run()
        {
            //BasicGenericClass();
            //MultipleTypeGenericClass();
            ExpenseRepository();
            //EmployeeRepository();
        }

        private void BasicGenericClass()
        {
            Box<int> intBox = new Box<int>(20);
            intBox.Display();

            Box<string> stringBox = new Box<string>("Expense");
            stringBox.Display();
        }

        private void MultipleTypeGenericClass()
        {
            Pair<int, string> pair = new Pair<int, string>(1, "Apple");
            pair.Display();
        }

        private void ExpenseRepository()
        {
            GenericRepository<Expenses> expenseRepository = new GenericRepository<Expenses>();

            expenseRepository.Add(new Expenses
            {
                id = 1,
                amount = 500,
                description = "Hotel"
            });
            expenseRepository.Add(new Expenses
            {
                id = 2,
                amount = 1000,
                description = "Travel"
            });

            Expenses expense = expenseRepository.GetById(2);

            Console.WriteLine($"Price: {expense.amount}");
            Console.WriteLine($"Description: {expense.description}");
        }

        private void EmployeeRepository()
        {
            GenericRepository<Employees> employeeRepository = new GenericRepository<Employees>();

            employeeRepository.Add(new Employees
            {
                id = 1,
                name = "Hardik"
            });
            employeeRepository.Add(new Employees
            {
                id = 2,
                name = "Amit"
            });

            Employees employee = employeeRepository.GetById(1);
            Console.WriteLine($"Name: {employee.name}");
        }
    }
}