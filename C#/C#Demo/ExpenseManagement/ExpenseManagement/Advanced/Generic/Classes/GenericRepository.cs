using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Classes
{
    internal class GenericRepository<T> where T : class, IEntity, new()
    {
        private List<T> items = new List<T>();

        /// <summary>
        /// Adds an item to the generic repository.
        /// </summary>
        public void Add(T item)
        {
            items.Add(item);

            Console.WriteLine($"{item.id} added Successfully");
        }

        /// <summary>
        /// Retrieves an item from the repository by its ID.
        /// </summary>
        public T GetById(int id)
        {
            foreach(T item in items)
            {
                if(item.id == id)
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>
        /// Retrieves all items stored in the repository.
        /// </summary>
        public List<T> getAll()
        {
            return items;
        }
    }
}
