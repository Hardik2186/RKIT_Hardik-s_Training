using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpenseManagement.Advanced.Lambda
{
    public class LambdaDemo
    {
        /// <summary>
        /// Runs the selected lambda expression demonstrations.
        /// </summary>
        public void Run()
        {
            BasicLambda();
            //LambdaWithMultipleParameters();
            //LambdaWithStatementBody();
            //FuncExample();
            //ActionExample();
            //PredicateExample();
            //LambdaWithList();
            //LambdaWithObjects();
            //LambdaWithWhere();
            //LambdaWithSelect();
            //LambdaWithOrderBy();
            //LambdaWithMultipleConditions();
            //LambdaWithVariable();
            //LambdaWithMethod();
            //RealWorldExample();
        }

        public delegate bool EmployeeDelegate(Employee employee);

        /// <summary>
        /// Demonstrates basic lambda expressions with Func and a custom delegate.
        /// </summary>
        private void BasicLambda()
        {
            //Lambda takes one parameter and returns its square
            Func<int, int> square = x => x * x;
            Console.WriteLine(square(5));

            List<Employee> employees = GetEmployees();
            EmployeeDelegate employeeDelegate = e => e.Salary > 50000;
            Console.WriteLine(employeeDelegate(employees[4]));
        }

        /// <summary>
        /// Demonstrates a lambda expression with multiple parameters.
        /// </summary>
        private void LambdaWithMultipleParameters()
        {
            //Lambda takes two parameters and returns their sum
            Func<int, int, int> add = (a, b) => a + b;
            Console.WriteLine(add(10, 20));
        }

        /// <summary>
        /// Demonstrates a statement-bodied lambda expression with multiple statements.
        /// </summary>
        private void LambdaWithStatementBody()
        {
            //Statement lambda is used when multiple statements are required
            Func<int, string> checkNumber = number =>
            {
                if (number > 0)
                    return "Positive";

                if (number < 0)
                    return "Negative";

                return "Zero";
            };

            Console.WriteLine(checkNumber(-10));
        }

        /// <summary>
        /// Demonstrates using Func delegates with lambda expressions.
        /// </summary>
        private void FuncExample()
        {
            //Func represents a delegate that returns a value
            Func<int, int> doubleNumber = x => x * 2;
            Console.WriteLine(doubleNumber(10));

            //Last generic type is the return type
            Func<int, int, int> multiply = (a, b) => a * b;
            Console.WriteLine(multiply(5, 4));
        }

        /// <summary>
        /// Demonstrates using an Action delegate with a lambda expression.
        /// </summary>
        private void ActionExample()
        {
            //Action represents a delegate that does not return a value
            Action<string> printName = name => Console.WriteLine($"Employee: {name}");
            printName("Hardik");
        }

        /// <summary>
        /// Demonstrates using a Predicate delegate to evaluate a condition.
        /// </summary>
        private void PredicateExample()
        {
            //Predicate represents a delegate that returns true or false
            Predicate<int> isEven = number => number % 2 == 0;

            Console.WriteLine(isEven(10));
            Console.WriteLine(isEven(7));
        }

        /// <summary>
        /// Demonstrates using a lambda expression with List.ForEach.
        /// </summary>
        private void LambdaWithList()
        {
            List<int> numbers = new List<int> { 10, 15, 20, 25, 30 };

            //ForEach executes the lambda for every item
            numbers.ForEach(number => Console.WriteLine(number));
        }

        /// <summary>
        /// Demonstrates using lambda expressions to filter objects based on their properties.
        /// </summary>
        private void LambdaWithObjects()
        {
            List<Employee> employees = GetEmployees();

            //Lambda accesses a property of the current Employee
            IEnumerable<Employee> result = employees.Where(employee => employee.Salary > 50000);

            foreach (Employee employee in result)
                Console.WriteLine($"{employee.Name} - {employee.Salary}");
        }

        /// <summary>
        /// Demonstrates filtering elements using LINQ Where with a lambda expression.
        /// </summary>
        private void LambdaWithWhere()
        {
            List<int> numbers = new List<int> { 5, 10, 15, 20, 25 };

            //Where uses lambda to filter elements
            var result = numbers.Where(number => number > 10);

            foreach (int number in result)
                Console.WriteLine(number);
        }

        /// <summary>
        /// Demonstrates transforming elements using LINQ Select with a lambda expression.
        /// </summary>
        private void LambdaWithSelect()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            //Select uses lambda to transform every element
            var squares = numbers.Select(number => number * number);

            foreach (int square in squares)
                Console.WriteLine(square);
        }

        /// <summary>
        /// Demonstrates sorting objects using LINQ OrderBy and OrderByDescending with lambda expressions.
        /// </summary>
        private void LambdaWithOrderBy()
        {
            List<Employee> employees = GetEmployees();

            //OrderBy sorts using the value returned by the lambda
            var result = employees.OrderBy(employee => employee.Salary);

            foreach (Employee employee in result)
                Console.WriteLine($"{employee.Name} - {employee.Salary}");

            //OrderByDescending sorts from highest to lowest
            var descendingResult = employees.OrderByDescending(employee => employee.Salary);

            foreach (Employee employee in descendingResult)
                Console.WriteLine($"{employee.Name} - {employee.Salary}");
        }

        /// <summary>
        /// Demonstrates using multiple conditions inside a lambda expression.
        /// </summary>
        private void LambdaWithMultipleConditions()
        {
            List<Employee> employees = GetEmployees();

            //Lambda can contain multiple conditions
            var result = employees.Where(employee => employee.Salary > 50000 && employee.Id > 1);

            foreach (Employee employee in result)
                Console.WriteLine($"{employee.Name} - {employee.Salary}");
        }

        /// <summary>
        /// Demonstrates using a variable from the surrounding scope inside a lambda expression.
        /// </summary>
        private void LambdaWithVariable()
        {
            List<Employee> employees = GetEmployees();
            decimal minimumSalary = 50000;

            //Lambda can use a variable from the surrounding scope
            var result = employees.Where(employee => employee.Salary > minimumSalary);

            foreach (Employee employee in result)
                Console.WriteLine($"{employee.Name} - {employee.Salary}");
        }

        /// <summary>
        /// Demonstrates passing a compatible method instead of a lambda expression to LINQ.
        /// </summary>
        private void LambdaWithMethod()
        {
            List<int> numbers = new List<int> { 5, 10, 15, 20, 25 };

            //Lambda logic can be replaced by a compatible method
            var result = numbers.Where(IsGreaterThanTen);

            foreach (int number in result)
                Console.WriteLine(number);
        }

        /// <summary>
        /// Determines whether the specified number is greater than ten.
        /// </summary>
        private bool IsGreaterThanTen(int number)
        {
            //Returns true when the number is greater than ten
            return number > 10;
        }

        /// <summary>
        /// Demonstrates a real-world LINQ workflow using filtering, sorting, and projection.
        /// </summary>
        private void RealWorldExample()
        {
            List<Employee> employees = GetEmployees();

            //Filter employees with salary greater than 50000
            var highSalaryEmployees = employees.Where(employee => employee.Salary > 50000);

            //Sort employees by salary from highest to lowest
            var sortedEmployees = highSalaryEmployees.OrderByDescending(employee => employee.Salary);

            //Select only employee names
            var employeeNames = sortedEmployees.Select(employee => employee.Name);

            foreach (string name in employeeNames)
                Console.WriteLine(name);
        }

        /// <summary>
        /// Creates and returns a list of sample employees.
        /// </summary>
        private List<Employee> GetEmployees()
        {
            return new List<Employee>
            {
                new Employee { Id = 1, Name = "Hardik", Salary = 45000 },
                new Employee { Id = 2, Name = "Rahul", Salary = 60000 },
                new Employee { Id = 3, Name = "Amit", Salary = 75000 },
                new Employee { Id = 4, Name = "Jay", Salary = 40000 }
            };
        }

    }

    /// <summary>
    /// Represents an employee with an ID, name, and salary.
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
    }
}