using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3_OOP_session3
{
    internal class Library
    {
        public List<Book> books { get;} = new List<Book>();

        List<Member> members { get;} = new List<Member>();

        public void Add(Book book)
        {
            books.Add(book);
            Console.WriteLine($"Book has been Added");
        }

        public void RegisterMember(Member member)
        {
            members.Add(member);
        }
        public void ShowAllBooks()
        {
            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
        }

        public void ShowAvailability()
        {
            foreach(Book book in books)
            {
                if (book.IsAvailable)
                    Console.WriteLine($"{book} is Available");
                Console.WriteLine($"{book} is not Available");
            }
        }
    }
}
