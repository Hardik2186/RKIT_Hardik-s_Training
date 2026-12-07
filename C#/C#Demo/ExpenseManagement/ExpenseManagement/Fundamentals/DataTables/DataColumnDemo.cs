using System;
using System.Data;

namespace ExpenseManagement.Fundamentals.DataTables
{
    public class DataColumnDemo // we use it when we do many things in one column for clean structure
    {
        public void Run()
        {
            DataTable expenseTable = new DataTable("ExpenseClaims");

            // Create ExpenseId column
            DataColumn expenseIdColumn = new DataColumn("ExpenseId", typeof(int));
            expenseIdColumn.AutoIncrement = true;
            expenseIdColumn.AutoIncrementSeed = 1; //starting point indicate
            expenseIdColumn.AutoIncrementStep = 1;
            expenseIdColumn.AllowDBNull = false;

            // Create EmployeeId column
            DataColumn employeeIdColumn = new DataColumn("EmployeeId", typeof(int));
            employeeIdColumn.AllowDBNull = false;

            // Create Category column
            DataColumn categoryColumn = new DataColumn("Category", typeof(string));
            categoryColumn.AllowDBNull = false;

            // Create Amount column
            DataColumn amountColumn = new DataColumn("Amount", typeof(decimal));
            amountColumn.AllowDBNull = false;

            // Create Status column
            DataColumn statusColumn = new DataColumn("Status", typeof(string));
            statusColumn.DefaultValue = "Pending";

            // Add columns to DataTable
            expenseTable.Columns.Add(expenseIdColumn);
            expenseTable.Columns.Add(employeeIdColumn);
            expenseTable.Columns.Add(categoryColumn);
            expenseTable.Columns.Add(amountColumn);
            expenseTable.Columns.Add(statusColumn);

            // Set ExpenseId as Primary Key
            expenseTable.PrimaryKey = new DataColumn[]
            {
                expenseIdColumn
            };

            // Rename Category column
            categoryColumn.ColumnName = "ExpenseCategory";

            // Modify column property
            amountColumn.AllowDBNull = true;

            // Check whether column exists
            if (expenseTable.Columns.Contains("Amount"))
            {
                Console.WriteLine("Amount column exists.");
            }

            // Remove Status column
            expenseTable.Columns.Remove("Status");

            // Display columns
            Console.WriteLine("\nColumns:");

            foreach (DataColumn column in expenseTable.Columns)
            {
                Console.WriteLine(
                    $"Name: {column.ColumnName}, " +
                    $"Type: {column.DataType.Name}, " +
                    $"AllowDBNull: {column.AllowDBNull}, " +
                    $"Unique: {column.Unique}"
                );
            }
        }
    }
}