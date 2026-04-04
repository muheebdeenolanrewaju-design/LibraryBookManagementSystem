using System;
using System.Collections.Generic;

public static class LibraryService
{
    private static List<Book> books = new List<Book>();

    // ADD BOOK
    public static void AddBook(string title, string author)
    {
        Book book = new Book(title, author);
        books.Add(book);
        Console.WriteLine("Book added successfully!");
    }

    // VIEW ALL BOOKS
    public static void ViewAllBooks()
    {
        foreach (var book in books)
        {
            Console.WriteLine($"<------------->\n{book.Title} - {book.ISBN} - Available: {book.IsAvailable}");
        }
    }

    // FIND BOOK
    public static Book FindByISBN(string isbn)
    {
        return books.Find(b => b.ISBN == isbn);
    }

    // DELETE BOOK
    public static void DeleteBook(string isbn)
    {
        var book = FindByISBN(isbn);

        if (book == null)
        {
            Console.WriteLine("<---------->\nBook not found!");
            return;
        }

        books.Remove(book);
        Console.WriteLine("<---------->\nBook deleted!");
    }

    // COUNT AVAILABLE
    public static void CountAvailable()
    {
        int count = books.FindAll(b => b.IsAvailable).Count;
        Console.WriteLine($"<---------->\nAvailable Books: {count}");
    }

    // BORROW BOOK
    public static void BorrowBook(string isbn)
    {
        var book = FindByISBN(isbn);

        if (book == null)
        {
            Console.WriteLine("<---------->\nBook not found!");
            return;
        }

        if (!book.IsAvailable)
        {
            Console.WriteLine("<---------->\nBook already borrowed!");
            return;
        }

        book.IsAvailable = false;
        Console.WriteLine("<---------->\nBook borrowed successfully!");
    }

    // RETURN BOOK
    public static void ReturnBook(string isbn)
    {
        var book = FindByISBN(isbn);

        if (book == null)
        {
            Console.WriteLine("<---------->\nBook not found!");
            return;
        }

        book.IsAvailable = true;
        Console.WriteLine("<---------->\nBook returned!");
    }

    // VIEW AVAILABLE
    public static void ViewAvailableBooks()
    {
        foreach (var book in books)
        {
            if (book.IsAvailable)
            {
                Console.WriteLine($"<---------->\n{book.Title} - {book.ISBN}");
            }
        }
    }
}
