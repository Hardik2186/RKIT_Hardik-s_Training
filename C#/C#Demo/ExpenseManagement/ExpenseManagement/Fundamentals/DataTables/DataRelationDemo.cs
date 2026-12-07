using System;
using System.Data;

namespace ExpenseManagement.Fundamentals.DataTables
{
    public class DataRelationDemo
    {
        public void Run()
        {
            DataSet dataSet = new DataSet();

            DataTable employees = new DataTable("Employees");
            employees.Columns.Add("EmployeeId", typeof(int));
            employees.Columns.Add("Name", typeof(string));

            employees.PrimaryKey = new DataColumn[]
            {
                employees.Columns["EmployeeId"]
            };

            employees.Rows.Add(1, "Hardik");
            employees.Rows.Add(2, "Rahul");

            DataTable expenses = new DataTable("Expenses");
            expenses.Columns.Add("ExpenseId", typeof(int));
            expenses.Columns.Add("EmployeeId", typeof(int));
            expenses.Columns.Add("Category", typeof(string));
            expenses.Columns.Add("Amount", typeof(decimal));

            expenses.Rows.Add(101, 1, "Travel", 2000);
            expenses.Rows.Add(102, 1, "Food", 500);
            expenses.Rows.Add(103, 2, "Hotel", 3000);

            dataSet.Tables.Add(employees);
            dataSet.Tables.Add(expenses);

            DataRelation relation = new DataRelation(
                "EmployeeExpenses",
                employees.Columns["EmployeeId"],
                expenses.Columns["EmployeeId"]);

            dataSet.Relations.Add(relation);

            Console.WriteLine("Relations: " + dataSet.Relations.Count);

            DataRow employee = employees.Rows[0];

            DataRow[] childExpenses = employee.GetChildRows("EmployeeExpenses");

            Console.WriteLine(
                "\nExpenses of " +
                employee["Name"]);

            foreach (DataRow expense in childExpenses)
            {
                Console.WriteLine(
                    expense["Category"] +
                    " - " +
                    expense["Amount"]);
            }

            DataRow childExpense = expenses.Rows[0];

            DataRow parentEmployee =
                childExpense.GetParentRow("EmployeeExpenses");

            Console.WriteLine("\nEmployee of expense: " +parentEmployee["Name"]);

        }
    }
}