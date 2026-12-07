
using System;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExpenseManagement.Fundamentals.DateStringMath
{
    public class DateStringMathExample
    {
        public void Run()
        {
            // =========================================================
            // 1. DATETIME
            // =========================================================

            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;
          
            Console.WriteLine("Current Date & Time : " + now);
            Console.WriteLine("Today's Date        : " + today);

            // Getting individual parts of a date
            Console.WriteLine("Year   : " + now.Year);
            Console.WriteLine("Month  : " + now.Month);
            Console.WriteLine("Day    : " + now.Day);
            Console.WriteLine("Hour   : " + now.Hour);
            Console.WriteLine("Minute : " + now.Minute);
            Console.WriteLine("Second : " + now.Second);
            Console.WriteLine(now.ToString("dd/MM/yyyy"));


            // Date manipulation

            // AddDays() → moves the date forward/backward by given days
            DateTime after7Days = now.AddDays(7);

            // AddMonths() → moves the date forward/backward by given months
            DateTime after1Month = now.AddMonths(1);

            // AddYears() → moves the date forward/backward by given years
            DateTime after1Year = now.AddYears(1);

            Console.WriteLine("After 7 Days  : " + after7Days);
            Console.WriteLine("After 1 Month : " + after1Month);
            Console.WriteLine("After 1 Year  : " + after1Year);


            // =========================================================
            // 2. TIMESPAN
            // =========================================================

            DateTime startDate = new DateTime(2026, 8, 1);
            DateTime endDate = new DateTime(2026, 8, 10);

            // Subtracting two DateTimes gives a TimeSpan
            TimeSpan difference = endDate - startDate;

            Console.WriteLine("Days Difference : " + difference.Days);
            Console.WriteLine("Hours Difference: " + difference.Hours);


            // =========================================================
            // 3. STRING
            // =========================================================

            string name = "  Hardik  ";

            // Length → number of characters in string
            Console.WriteLine("Length : " + name.Length);

            // Trim() → removes spaces from beginning and end
            string trimmedName = name.Trim();

            // ToUpper() → converts text to uppercase
            Console.WriteLine("Upper : " + trimmedName.ToUpper());

            // ToLower() → converts text to lowercase
            Console.WriteLine("Lower : " + trimmedName.ToLower());


            // Searching inside string

            string status = "Pending Approval";

            // Contains() → checks whether specified text exists
            Console.WriteLine(
                "Contains Pending : " +
                status.Contains("Pending")
            );

            // StartsWith() → checks whether string starts with specified text
            Console.WriteLine(
                "Starts With Pending : " +
                status.StartsWith("Pending")
            );

            // EndsWith() → checks whether string ends with specified text
            Console.WriteLine(
                "Ends With Approval : " +
                status.EndsWith("Approval")
            );


            // Replacing text

            // Replace() → replaces one piece of text with another
            string newStatus = status.Replace(
                "Pending",
                "Approved"
            );

            Console.WriteLine("New Status : " + newStatus);


            // Extracting part of a string

            string employeeName = "Hardik";

            // Substring(startIndex, length)
            // Extracts a specific portion of a string
            string shortName = employeeName.Substring(0, 3);

            Console.WriteLine("Substring : " + shortName);


            // Splitting a string

            string employeeData = "Hardik,Surat,Developer";

            // Split() → breaks one string into multiple parts
            string[] data = employeeData.Split(',');

            Console.WriteLine("Name : " + data[0]);
            Console.WriteLine("City : " + data[1]);
            Console.WriteLine("Role : " + data[2]);


            // =========================================================
            // 4. STRING BUILDER
            // =========================================================

            StringBuilder builder = new StringBuilder();

            // Append() → adds text at the end
            builder.Append("Claim ID: ");
            builder.Append(101);

            builder.Append(" | Status: ");
            builder.Append("Pending");

            Console.WriteLine(builder.ToString());


            // =========================================================
            // 5. MATH
            // =========================================================

            // Abs() → converts negative number to positive
            // Useful when you only care about the distance/difference
            // and not whether the value is positive or negative.
            Console.WriteLine("Absolute : " + Math.Abs(-500));


            // Round() → rounds a decimal number to specified digits
            // Useful for money, percentages and calculated values.
            Console.WriteLine(
                "Rounded : " +
                Math.Round(7543.6789, 2)
            );


            // Ceiling() → always rounds UP to the next whole number
            // Example: 10.2 becomes 11
            Console.WriteLine(
                "Ceiling : " +
                Math.Ceiling(10.2)
            );


            // Floor() → always rounds DOWN to the previous whole number
            // Example: 10.9 becomes 10
            Console.WriteLine(
                "Floor : " +
                Math.Floor(10.9)
            );


            // Max() → returns the LARGER value
            // Useful when you need to find the highest value
            // between two or more values.
            Console.WriteLine(
                "Maximum : " +
                Math.Max(5000, 7000)
            );


            // Min() → returns the SMALLER value
            // Useful when you need to find the lowest value
            // between two or more values.
            Console.WriteLine(
                "Minimum : " +
                Math.Min(5000, 7000)
            );


            // Pow() → raises a number to a power
            // Example: 2^3 = 8
            Console.WriteLine(
                "Power : " +
                Math.Pow(2, 3)
            );


            // Sqrt() → returns square root of a number
            // Example: square root of 25 = 5
            Console.WriteLine(
                "Square Root : " +
                Math.Sqrt(25)
            );
        }
    }
}

