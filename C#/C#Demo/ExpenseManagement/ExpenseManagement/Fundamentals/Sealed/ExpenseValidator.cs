using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.Sealed
{
    internal sealed class ExpenseValidator
    {
        public bool Validate(decimal Amount)
        {
            return Amount > 0;
        }
    }

    /*class TravelExpenseValidator : ExpenseValidator
    {
        public bool Validate(decimal Amount)
        {
            return Amount > 0;
        }
    }*/
    
    // sealed method
    class Employee
    {
        public virtual void Display()
        {
            Console.WriteLine("This is Employee Class");
        }
    }

    class Manager : Employee
    {
        public sealed override void Display()
        {
            Console.WriteLine("This is Manager Class");
        }
    }

    /*class SeniorManager : Manager
    {
        public override void Display() // it show error becuase sealed method
        {
            Console.WriteLine("This is senior Manager Class");
        }
    }*/
}
