using ExpenseReimbursementSystem.Components;
using ExpenseReimbursementSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseReimbursementSystem.Menus
{
    /// <summary>
    /// Defines the menu options available to accountants.
    /// </summary>
    internal class AccountantMenu : MenuBase
    {
        protected override string title => "Accountant Menu";

        protected override Dictionary<int, (string label, Action Action)> options => new()
        {
            { 1, ("View Pending Reimbursements", () => new PendingReimbursements().Run()) },
            { 2, ("Reimburse Claim",             () => new ReimburseClaim().Run()) },
            { 3, ("Create Expense Claim", () => new CreateClaim().Run()) },
            { 4, ("View My Claims",       () => new ViewMyClaims().Run()) },
            { 5, ("Submit Claims",        () => new SubmitClaims().Run()) },
        };
    }
}
