using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3_OOP_session3
{
    internal class EBook : Book
    {
        private int id;
        private string name;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public override void DisplayBookInfo()
        {
            Console.WriteLine($"Book Id: {Id}");
            Console.WriteLine($"Book Name: {Name}");
        }
    }
}
