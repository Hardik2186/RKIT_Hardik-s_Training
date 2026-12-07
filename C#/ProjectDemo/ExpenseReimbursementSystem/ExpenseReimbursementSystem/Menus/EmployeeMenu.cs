using ExpenseReimbursementSystem.Components;
using ExpenseReimbursementSystem.Entities;
using ExpenseReimbursementSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseReimbursementSystem.Menus
{
    /// <summary>
    /// Defines the menu options available to employees.
    /// </summary>
    internal class EmployeeMenu : MenuBase
    {
        //protected override string title { get; } = "Employee Menu";
        protected override string title => "Employee Menu";

        protected override Dictionary<int, (string label, Action Action)> options => new()
        {
            { 1, ("Create Expense Claim", () => new CreateClaim().Run()) },
            { 2, ("View My Claims",       () => new ViewMyClaims().Run()) },
            { 3, ("Submit Claims",        () => new SubmitClaims().Run()) },
            { 4, ("View Claim Details",   () => new ViewClaims().Run()) }
        };
    }
}
