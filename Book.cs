using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3_OOP_session3
{
    internal class Book
    {
        private string title;
        private string author;
        private string isbn;
        private bool isAvailable;
        private bool isBorrowed;

       public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        public string ISBN
        {
            get { return isbn; }
            set { isbn = value; }
        }

        public bool IsAvailable
        {
            get { return isAvailable; }
            set { isAvailable = value; }
        }

        public bool IsBorrowed
        {
            get { return isBorrowed; }
            set { isBorrowed = value; }
        }

        public virtual void DisplayBookInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Available: {IsAvailable}");
        }
    }
}
