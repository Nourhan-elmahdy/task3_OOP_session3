using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3_OOP_session3
{
    internal class Member
    {
        private string name;
        private int memeberId;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
            
        public int MemberId
        {
            get { return MemberId; }
            set { MemberId = value; }

        }
        int counter = 0;
        public void BorrowBook(Book book)
        {
            if (!book.IsAvailable)
            {
                Console.WriteLine("book is not Found");
                return;
            }
            if (book.IsBorrowed)
            {
                Console.WriteLine("Book is Already Borrowed");
                return;
            }

            if (counter > 3)
            {
                Console.WriteLine($"you reached the limit of borrowing books. Try returning a book");
            }
            book.IsBorrowed = true;
            Console.WriteLine($"you borrowed: {book.Title}");
            counter++;
        }

        public void ReturnBook(Book book)
        {
            if (!book.IsAvailable)
            {
                Console.WriteLine("Book is not found");
                return;
            }

            if (!book.IsBorrowed)
            {
                Console.WriteLine("Book is not Borrowed");
                return;
            }

            book.IsBorrowed = false;
            Console.WriteLine($"you returned: {book.Title}");
            counter--;
        }
    }
}
