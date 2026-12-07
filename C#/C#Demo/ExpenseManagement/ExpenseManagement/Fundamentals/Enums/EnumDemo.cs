using System;

namespace ExpenseManagement.Fundamentals.Enums
{
    internal class EnumDemo
    {
        public void Run()
        {
            UserRole role = UserRole.Employee;
            ClaimStatus status = ClaimStatus.Approved;
            ApprovalLevel approvalLevel = ApprovalLevel.Accounts;

            Console.WriteLine($"User's Role is {role}");
            Console.WriteLine($"Claim Status is {status}");
            Console.WriteLine($"Approval is at {approvalLevel} Level");

            int value = (int)ClaimStatus.Reimbursed;

            Console.WriteLine(value);


            // Enum.IsDefined() - Check whether a value exists in enum
            bool isValidRole = Enum.IsDefined(typeof(UserRole), "Employee");
            Console.WriteLine($"Employee is valid role: {isValidRole}");

            bool isValidStatus = Enum.IsDefined(typeof(ClaimStatus), 3);
            Console.WriteLine($"3 is valid status: {isValidStatus}");

            // Enum.Parse() - Convert string to enum
            //UserRole parsedRole = (UserRole)Enum.Parse(typeof(UserRole), "HR");
            UserRole parsedRole = Enum.Parse<UserRole>("HR",true); // true-ignorecase
            Console.WriteLine($"Parsed Role: {parsedRole}");

            // Enum.TryParse() - Safely convert string to enum
            if (Enum.TryParse<ClaimStatus>("Approved", out ClaimStatus parsedStatus))
            {
                Console.WriteLine($"Parsed Status: {parsedStatus}");
            }

            // Enum.GetNames() - Get all enum names - return string
            string[] roleNames = Enum.GetNames<UserRole>();

            Console.WriteLine("All User Roles:");

            foreach (string roleName in roleNames)
            {
                Console.WriteLine(roleName);
            }

            // Enum.GetValues() - Get all enum values - return object
            Console.WriteLine("All Claim Statuses:");

            foreach (ClaimStatus claimStatus in Enum.GetValues<ClaimStatus>())
            {
                Console.WriteLine(claimStatus);
            }

            // Convert enum to integer
            int statusValue = (int)status;
            Console.WriteLine($"Status numeric value: {statusValue}");

            // Convert integer to enum
            ClaimStatus statusFromNumber = (ClaimStatus)3;
            Console.WriteLine($"Status from number: {statusFromNumber}");

            // Enum.IsDefined() with integer
            if (Enum.IsDefined(typeof(ClaimStatus), 3))
            {
                Console.WriteLine("3 is a valid ClaimStatus value.");
            }

            // Enum.TryParse() with integer
            if (Enum.TryParse<ClaimStatus>("3", out ClaimStatus numberStatus))
            {
                Console.WriteLine($"Integer converted to enum: {numberStatus}");
            }
        }
    }
}