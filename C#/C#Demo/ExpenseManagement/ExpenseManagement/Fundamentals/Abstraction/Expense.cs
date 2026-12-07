using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.Abstraction
{
    public abstract class Expense
    {
        public decimal Amount { get; set; }

        void Display() {
            Console.WriteLine("Abstract class created");
        }
        public abstract bool Validate(decimal Amount);
    }

    public class TravelExpense : Expense
    {
        public override bool Validate(decimal Amount)
        {
            return Amount > 0;
        }
    }
}
