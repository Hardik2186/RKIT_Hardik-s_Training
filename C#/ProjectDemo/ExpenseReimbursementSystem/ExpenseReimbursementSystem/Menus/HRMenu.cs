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
    /// Defines the menu options available to HR users.
    /// </summary>
    internal class HRMenu : MenuBase
    {
        protected override string title => "HR Menu";

        protected override Dictionary<int, (string label, Action Action)> options => new()
        {
            { 1, ("Add Employee",       () => new AddEmployee().Run()) },
            { 2, ("Add Event",          () => new AddEvent().Run()) },
            { 3, ("Add Claim",          () => new CreateClaim().Run()) },
            { 4, ("My Claims",          () => new ViewMyClaims().Run()) },
            { 5, ("Submit Claims",      () => new SubmitClaims().Run()) },
            { 6, ("View Pending Claims",() => new PendingClaims().Run()) }
        };
    }
}