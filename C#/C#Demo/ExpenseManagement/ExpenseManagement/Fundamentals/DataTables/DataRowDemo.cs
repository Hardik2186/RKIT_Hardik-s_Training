using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.DataTables
{
    internal class DataRowDemo
    {
        public void Run()
        {
            DataTable expenseTable = new DataTable("ExpenseClaims");

            // Create columns
            DataColumn expenseIdColumn = new DataColumn("ExpenseId", typeof(int));
            expenseIdColumn.AutoIncrement = true;
            expenseIdColumn.AutoIncrementSeed = 1;
            expenseIdColumn.AutoIncrementStep = 1;
            expenseIdColumn.AllowDBNull = false;

            DataColumn employeeIdColumn = new DataColumn("EmployeeId", typeof(int));
            employeeIdColumn.AllowDBNull = false;

            DataColumn categoryColumn = new DataColumn("Category", typeof(string));
            categoryColumn.AllowDBNull = false;

            DataColumn amountColumn = new DataColumn("Amount", typeof(decimal));
            amountColumn.AllowDBNull = false;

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

            // Create first DataRow
            DataRow row1 = expenseTable.NewRow();
            row1["EmployeeId"] = 101;
            row1["Category"] = "Travel";
            row1["Amount"] = 500;
            expenseTable.Rows.Add(row1);

            // Create second DataRow
            DataRow row2 = expenseTable.NewRow();
            row2["EmployeeId"] = 102;
            row2["Category"] = "Food";
            row2["Amount"] = 800;
            row2["Status"] = "Approved";
            expenseTable.Rows.Add(row2);

            // Create third DataRow using Rows.Add
            expenseTable.Rows.Add(null, 103, "Office", 1200, "Pending");

            // Read specific DataRow
            DataRow firstRow = expenseTable.Rows[0];

            Console.WriteLine("\nFirst Row:");
            Console.WriteLine(
                $"Id: {firstRow["ExpenseId"]}, " +
                $"EmployeeId: {firstRow["EmployeeId"]}, " +
                $"Category: {firstRow["Category"]}, " +
                $"Amount: {firstRow["Amount"]}, " +
                $"Status: {firstRow["Status"]}"
            );

            // Modify DataRow
            firstRow["Amount"] = 700;
            firstRow["Status"] = "Approved";

            // Check whether value is NULL
            if (firstRow.IsNull("Status"))
            {
                Console.WriteLine("Status is NULL.");
            }
            else
            {
                Console.WriteLine("Status is not NULL.");
            }

            // Find DataRow using Primary Key
            DataRow foundRow = expenseTable.Rows.Find(2);

            if (foundRow != null)
            {
                Console.WriteLine(
                    $"\nFound Row: {foundRow["EmployeeId"]} - {foundRow["Category"]}"
                );
            }

            // Check DataRow state
            Console.WriteLine($"\nRow State: {firstRow.RowState}");

            // Reject changes
            firstRow["Amount"] = 1000;
            firstRow.RejectChanges();

            // Delete DataRow
            DataRow rowToDelete = expenseTable.Rows[1];
            rowToDelete.Delete();

            // Accept changes
            expenseTable.AcceptChanges();

            // Remove DataRow directly
            DataRow rowToRemove = expenseTable.Rows[1];
            expenseTable.Rows.Remove(rowToRemove);

            // Add a new row after deletion
            DataRow newRow = expenseTable.NewRow();
            newRow["EmployeeId"] = 104;
            newRow["Category"] = "Hotel";
            newRow["Amount"] = 2500;
            expenseTable.Rows.Add(newRow);

            // Read DataRows
            Console.WriteLine("\nAll Rows:");

            foreach (DataRow row in expenseTable.Rows)
            {
                Console.WriteLine(
                    $"Id: {row["ExpenseId"]}, " +
                    $"EmployeeId: {row["EmployeeId"]}, " +
                    $"Category: {row["Category"]}, " +
                    $"Amount: {row["Amount"]}, " +
                    $"Status: {row["Status"]}, " +
                    $"State: {row.RowState}"
                );
            }

            // BeginEdit and EndEdit
            DataRow editRow = expenseTable.Rows[0];

            editRow.BeginEdit();
            editRow["Category"] = "Modified Travel";
            editRow["Amount"] = 1500;
            editRow.EndEdit();

            // Field<T>() to read values
            int employeeId = editRow.Field<int>("EmployeeId");
            string category = editRow.Field<string>("Category");
            decimal amount = editRow.Field<decimal>("Amount");

            Console.WriteLine(
                $"\nField<T>: {employeeId} - {category} - {amount}"
            );

            // SetField<T>() to modify values
            editRow.SetField("Amount", 2000m);

            Console.WriteLine($"Updated Amount: {editRow["Amount"]}");
        }
    }
}
