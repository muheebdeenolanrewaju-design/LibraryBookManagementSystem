using System;

public class Book
{
    // Properties
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; private set; }
    public bool IsAvailable { get; set; }
    public DateTime CreatedAt { get; private set; }

    // Static counter for ISBN generation
    private static int count = 1;

    // Constructor
    public Book(string title, string author)
    {
        Title = title;
        Author = author;

        ISBN = "ISBN/" + count.ToString("D5"); // Auto-generate
        count++;

        IsAvailable = true;
        CreatedAt = DateTime.Now;
    }
}