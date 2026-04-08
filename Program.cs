namespace task3_OOP_session3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1- Add Books\n2- Register Member\n3- Borrow a book\n4- Retuen a book\n5- Display All boo  ks and their Availablity");
            Library lib = new Library();
            Book book = new Book();
            Member member = new Member();

            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                 
                    Console.WriteLine($"Enter book title: ");
                    book.Title = Console.ReadLine();
                    Console.WriteLine($"Enter book's author: ");
                    book.Author = Console.ReadLine();
                    Console.WriteLine($"Enter book's ISBN: ");
                    book.ISBN = Console.ReadLine();
                    book.IsAvailable = true;

                    lib.books.Add(book);
                    break;

                case 2:
                    Console.WriteLine($"Enter member name: ");
                    member.Name = Console.ReadLine();
                    Console.WriteLine($"Enter member id: ");
                    member.MemberId = Convert.ToInt32(Console.ReadLine());
                    lib.RegisterMember(member); 
                    break;

                case 3:
                    member.BorrowBook(book);
                    break;

                case 4:
                    member.ReturnBook(book);
                    break;

                case 5:
                    lib.ShowAvailability();
                    break;

                default:
                    Console.WriteLine($"Enter a valid number");
                    break;
            }


            

            //book.DisplayBookInfo();

            //Member member = new Member();

            //member.BorrowBook(book);

            //book.IsBorrowed = true;
            //member.ReturnBook(book);
        }
    }
}
