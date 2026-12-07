using System;
using System.Data;

namespace ExpenseManagement.Fundamentals.DataTables
{
    public class DataSetDemo
    {
        public void Run()
        {
            DataSet dataSet = new DataSet("ExpenseManagement");

            DataTable employees = new DataTable("Employees");
            employees.Columns.Add("EmployeeId", typeof(int));
            employees.Columns.Add("Name", typeof(string));

            employees.Rows.Add(1, "Hardik");
            employees.Rows.Add(2, "Rahul");

            DataTable expenses = new DataTable("Expenses");
            expenses.Columns.Add("ExpenseId", typeof(int));
            expenses.Columns.Add("EmployeeId", typeof(int));
            expenses.Columns.Add("Amount", typeof(decimal));

            expenses.Rows.Add(101, 1, 2000);
            expenses.Rows.Add(102, 2, 3000);

            dataSet.Tables.Add(employees);
            dataSet.Tables.Add(expenses);

            Console.WriteLine(dataSet.Tables["Employees"].Rows[0]["Name"]);

            DataSet clone = dataSet.Clone();
            DataSet copy = dataSet.Copy();

            Console.WriteLine("Clone tables: " + clone.Tables.Count);
            Console.WriteLine("Copy tables: " + copy.Tables.Count);

            DataTable newExpenses = new DataTable("Expenses");
            newExpenses.Columns.Add("ExpenseId", typeof(int));
            newExpenses.Columns.Add("EmployeeId", typeof(int));
            newExpenses.Columns.Add("Amount", typeof(decimal));

            newExpenses.Rows.Add(103, 1, 5000);

            dataSet.Tables["Expenses"].Merge(newExpenses);

            Console.WriteLine("After Merge: " + dataSet.Tables["Expenses"].Rows.Count);

            DataSet mergedDataSet = new DataSet();
            mergedDataSet.Merge(dataSet);

            Console.WriteLine("Merged DataSet tables: " + mergedDataSet.Tables.Count);
        }
    }
}