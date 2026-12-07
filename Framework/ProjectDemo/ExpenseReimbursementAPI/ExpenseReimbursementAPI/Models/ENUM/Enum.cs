using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExpenseReimbursementAPI.Models.ENUM
{
    public enum UserRoles
    {
        Employee = 1,
        HR = 2,
        Accountant = 3,
        Admin = 4
    }

    public enum ApprovalLevel
    {
        HR,
        Accounts
    }

    public enum ApprovalStatus
    {
        Approved,
        Rejected
    }

    public enum ClaimStatus
    {
        Draft,
        PendingHR,
        PendingAccounts,
        Rejected,
        Reimbursed
    }

    public enum ReimbursementStatus
    {
        Pending,
        Paid
    }
}