using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExpenseManagement.Advanced.Generic.Classes;

namespace ExpenseManagement.Advanced.Generic
{
    internal class Employees : IEntity
    {
        public int id { get; set; }
        public string name { get; set; }
    }
}
