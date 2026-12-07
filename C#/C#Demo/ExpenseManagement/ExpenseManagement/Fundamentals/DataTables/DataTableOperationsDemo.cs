using System;
using System.Data;

namespace ExpenseManagement.Fundamentals.DataTables
{
    public class DataTableOperationsDemo
    {
        public void Run()
        {
            DataTable employeeTable = new DataTable("Employees");

            // Create Employee columns
            //employeeTable.Columns.Add("EmployeeId",typeof(int));
            DataColumn employeeIdColumn = new DataColumn("EmployeeId", typeof(int));
            employeeIdColumn.AllowDBNull = false;

            DataColumn employeeNameColumn = new DataColumn("EmployeeName", typeof(string));
            employeeNameColumn.AllowDBNull = false;

            // Add Employee columns
            employeeTable.Columns.Add(employeeIdColumn);
            employeeTable.Columns.Add(employeeNameColumn);

            // Set EmployeeId as Primary Key
            employeeTable.PrimaryKey = new DataColumn[]
            {
                employeeIdColumn
            };

            // Add Employees
            employeeTable.Rows.Add(101, "Hardik");
            employeeTable.Rows.Add(102, "Rahul");
            employeeTable.Rows.Add(103, "Amit");

            // Create Expense table
            DataTable expenseTable = new DataTable("ExpenseClaims");

            // Create Expense columns
            DataColumn expenseIdColumn = new DataColumn("ExpenseId", typeof(int));
            expenseIdColumn.AutoIncrement = true;
            expenseIdColumn.AutoIncrementSeed = 1;
            expenseIdColumn.AutoIncrementStep = 1;
            expenseIdColumn.AllowDBNull = false;

            DataColumn expenseEmployeeIdColumn = new DataColumn("EmployeeId", typeof(int));
            expenseEmployeeIdColumn.AllowDBNull = false;

            DataColumn categoryColumn = new DataColumn("Category", typeof(string));
            categoryColumn.AllowDBNull = false;

            DataColumn amountColumn = new DataColumn("Amount", typeof(decimal));
            amountColumn.AllowDBNull = false;

            DataColumn statusColumn = new DataColumn("Status", typeof(string));
            statusColumn.DefaultValue = "Pending";

            // Add Expense columns
            expenseTable.Columns.Add(expenseIdColumn);
            expenseTable.Columns.Add(expenseEmployeeIdColumn);
            expenseTable.Columns.Add(categoryColumn);
            expenseTable.Columns.Add(amountColumn);
            expenseTable.Columns.Add(statusColumn);

            // Set ExpenseId as Primary Key
            expenseTable.PrimaryKey = new DataColumn[]
            {
                expenseIdColumn
            };

            // Add Expenses
            expenseTable.Rows.Add(1, 101, "Travel", 500, "Pending");
            expenseTable.Rows.Add(2, 102, "Food", 1200, "Approved");
            expenseTable.Rows.Add(3, 103, "Office", 800, "Pending");

            DataRow dataRow = expenseTable.Rows[0];

            expenseTable.Rows.Remove(dataRow);

            // dataRow.Delete();
            // dataRow.RowState
            //expenseTable.AcceptChanges();

            // Clone() - Copy structure only
            DataTable clonedTable = expenseTable.Clone();

            Console.WriteLine("\nClone:");

            Console.WriteLine($"Table Name: {clonedTable.TableName}");
            Console.WriteLine($"Columns: {clonedTable.Columns.Count}");
            Console.WriteLine($"Rows: {clonedTable.Rows.Count}");
            Console.WriteLine($"Primary Key: {clonedTable.PrimaryKey.Length}");

            // Copy() - Copy structure and data
            DataTable copiedTable = expenseTable.Copy();

            Console.WriteLine("\nCopy:");

            Console.WriteLine($"Table Name: {copiedTable.TableName}");
            Console.WriteLine($"Columns: {copiedTable.Columns.Count}");
            Console.WriteLine($"Rows: {copiedTable.Rows.Count}");
            Console.WriteLine($"Primary Key: {copiedTable.PrimaryKey.Length}");

            // ImportRow() - Import DataRow into another DataTable
            DataTable importedTable = expenseTable.Clone();

            DataRow rowToImport = expenseTable.Rows[0];

            importedTable.ImportRow(rowToImport);

            Console.WriteLine("\nImportRow:");

            foreach (DataRow row in importedTable.Rows)
            {
                Console.WriteLine(
                    $"Id: {row["ExpenseId"]}, " +
                    $"EmployeeId: {row["EmployeeId"]}, " +
                    $"Category: {row["Category"]}, " +
                    $"Amount: {row["Amount"]}, " +
                    $"Status: {row["Status"]}"
                );
            }

            // Merge() - Merge another DataTable

            var result = from employee in employeeTable.AsEnumerable()
                         join expense in expenseTable.AsEnumerable()
                         on employee.Field<int>("EmployeeId")
                         equals expense.Field<int>("EmployeeId")
                         select new
                         {
                             id = employee.Field<int>("EmployeeId"),
                             name = employee.Field<string>("EmployeeName"),
                             amount = expense.Field<decimal>("Amount"),
                             category = expense.Field<string>("Category")
                         };

            Console.WriteLine("........................................");
            foreach (var row in result)
            {
                Console.WriteLine(
                    $"{row.id} {row.name} {row.category} {row.amount}");
            }

            DataTable anotherTable = expenseTable.Clone();

            anotherTable.Rows.Add(1, 104, "Travel", 1500, "Approved");
            anotherTable.Rows.Add(2, 105, "Food", 700, "Rejected");

            expenseTable.Merge(anotherTable);

            Console.WriteLine("\nAfter Merge:");

            foreach (DataRow row in expenseTable.Rows)
            {
                Console.WriteLine(
                    $"Id: {row["ExpenseId"]}, " +
                    $"EmployeeId: {row["EmployeeId"]}, " +
                    $"Category: {row["Category"]}, " +
                    $"Amount: {row["Amount"]}, " +
                    $"Status: {row["Status"]}"
                );
            }

            // Create Unique Constraint
            UniqueConstraint uniqueEmployeeConstraint =
                new UniqueConstraint(employeeIdColumn);

            employeeTable.Constraints.Add(uniqueEmployeeConstraint);

            // Check Unique Constraint
            Console.WriteLine("\nEmployee Constraints:");

            foreach (Constraint constraint in employeeTable.Constraints)
            {
                Console.WriteLine(
                    $"Constraint: {constraint.ConstraintName}, " +
                    $"Type: {constraint.GetType().Name}"
                );
            }

            // Create ForeignKeyConstraint
            ForeignKeyConstraint foreignKeyConstraint =
                new ForeignKeyConstraint(
                    employeeTable.Columns["EmployeeId"],
                    expenseTable.Columns["EmployeeId"]
                );

            expenseTable.Constraints.Add(foreignKeyConstraint);

            Console.WriteLine("\nExpense Constraints:");

            foreach (Constraint constraint in expenseTable.Constraints)
            {
                Console.WriteLine(
                    $"Constraint: {constraint.ConstraintName}, " +
                    $"Type: {constraint.GetType().Name}"
                );
            }

            // Test ForeignKeyConstraint
            try
            {
                expenseTable.Rows.Add(1,999, "Travel", 1000, "Pending");
            }
            catch (ConstraintException ex)
            {
                Console.WriteLine($"\nForeign Key Error: {ex.Message}");
            }

            // Test Unique Constraint
            try
            {
                employeeTable.Rows.Add(101, "Duplicate Employee");
            }
            catch (ConstraintException ex)
            {
                Console.WriteLine($"\nUnique Constraint Error: {ex.Message}");
            }

            // Display Primary Key
            Console.WriteLine("\nEmployee Primary Key:");

            foreach (DataColumn column in employeeTable.PrimaryKey)
            {
                Console.WriteLine($"Primary Key Column: {column.ColumnName}");
            }

            // Find row using Primary Key
            DataRow foundRow = employeeTable.Rows.Find(102);

            if (foundRow != null)
            {
                Console.WriteLine(
                    $"\nFound Employee: " +
                    $"{foundRow["EmployeeId"]} - " +
                    $"{foundRow["EmployeeName"]}"
                );
            }
        }
    }
}
