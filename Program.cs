
using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\nSelect Role:");
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. User");
            Console.WriteLine("3. Exit");

            string choice = Console.ReadLine();

            if (choice == "1")
                AdminMenu();
            else if (choice == "2")
                UserMenu();
            else
                break;
        }
    }

    static void AdminMenu()
    {
        while (true)
        {
            Console.WriteLine("\nAdmin Menu:");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. View All Books");
            Console.WriteLine("3. Find Book");
            Console.WriteLine("4. Delete Book");
            Console.WriteLine("5. Count Available");
            Console.WriteLine("6. Back");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Title: ");
                string title = Console.ReadLine();

                Console.Write("Author: ");
                string author = Console.ReadLine();

                LibraryService.AddBook(title, author);
            }
            else if (choice == "2")
                LibraryService.ViewAllBooks();

            else if (choice == "3")
            {
                Console.Write("ISBN: ");
                string isbn = Console.ReadLine();

                var book = LibraryService.FindByISBN(isbn);
                Console.WriteLine(book == null ? "Not found" : book.Title);
            }

            else if (choice == "4")
            {
                Console.Write("ISBN: ");
                LibraryService.DeleteBook(Console.ReadLine());
            }

            else if (choice == "5")
                LibraryService.CountAvailable();

            else break;
        }
    }

    static void UserMenu()
    {
        while (true)
        {
            Console.WriteLine("\nUser Menu:");
            Console.WriteLine("1. View Available");
            Console.WriteLine("2. Borrow Book");
            Console.WriteLine("3. Return Book");
            Console.WriteLine("4. Find Book");
            Console.WriteLine("5. Back");

            string choice = Console.ReadLine();

            if (choice == "1")
                LibraryService.ViewAvailableBooks();

            else if (choice == "2")
            {
                Console.Write("ISBN: ");
                LibraryService.BorrowBook(Console.ReadLine());
            }

            else if (choice == "3")
            {
                Console.Write("ISBN: ");
                LibraryService.ReturnBook(Console.ReadLine());
            }

            else if (choice == "4")
            {
                Console.Write("ISBN: ");
                var book = LibraryService.FindByISBN(Console.ReadLine());
                Console.WriteLine(book == null ? "Not found" : book.Title);
            }

            else break;
        }
    }
}
