using LibraryManagementSystem.Services;
using System;

class Program
{
    static async Task Main()
    {
        var service = new LibraryService();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n===== Library Management System =====");
            Console.WriteLine("1. Add Author");
            Console.WriteLine("2. Add Book");
            Console.WriteLine("3. View All Books");
            Console.WriteLine("4. View All Authors With Books Count");
            Console.WriteLine("5. Search Books by Title");
            Console.WriteLine("6. Search Books by Author");
            Console.WriteLine("7. Update Availability");
            Console.WriteLine("8. Delete Book");
            Console.WriteLine("9. Search by ISBN");
            Console.WriteLine("10.Sort Books By Title");
            Console.WriteLine("11.Sort Books By Year");
            Console.WriteLine("12.Get All Available Books");
            Console.WriteLine("0. Exit");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        AddAuthor(service);
                        break;

                    case "2":
                        await AddBook(service);
                        break;

                    case "3":
                        ViewBooks(service);
                        break;

                    case "4":
                        GetAllAuthors(service);
                        break;

                    case "5":
                        await SearchByTitle(service);
                        break;

                    case "6":
                        await SearchBooksByAuthor(service);
                        break;

                    case "7":
                        UpdateAvailability(service);
                        break;

                    case "8":
                        DeleteBook(service);
                        break;
                    case "9":
                        await SearchByISBN(service);
                        break;
                    case "10":
                        SortBooksByTitle(service);
                        break;
                    case "11":
                        SortBooksByYear(service);
                        break;
                    case "12":
                        GetAvailableBooks(service);
                        break;
                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    static void AddAuthor(LibraryService service)
    {
        Console.Write("Enter Author Name: ");
        var name = Console.ReadLine()!;

        Console.Write("Enter Email: ");
        var email = Console.ReadLine()!;

        Console.Write("Enter Birth date (yyyy-MM-dd):");
        DateOnly birthDate = DateOnly.Parse(Console.ReadLine()!);

        var author = service.AddAuthor(name, email, birthDate);
        Console.WriteLine($"Author added: {author}");
    }

    static async Task AddBook(LibraryService service)
    {
        Console.Write("Enter Title: ");
        var title = Console.ReadLine()!;

        Console.Write("Enter ISBN: ");
        var isbn = Console.ReadLine()!;

        Console.Write("Enter Author ID: ");
        int authorId = int.Parse(Console.ReadLine()!);

        Console.Write("Enter Publication Year: ");
        int year = int.Parse(Console.ReadLine()!);

        var book = await service.AddBook(title, isbn, authorId, year);
        Console.WriteLine($"Book added: {book}");
    }

    static void ViewBooks(LibraryService service)
    {
        var books = service.GetAllBooks();

        if (books.Count == 0)
        {
            Console.WriteLine("No books available.");
            return;
        }

        foreach (var book in books)
            Console.WriteLine(book);
    }

    static void GetAllAuthors(LibraryService service)
    {
        var authors = service.GetAllAuthorsWithBookCount();

        if (authors.Count == 0)
        {
            Console.WriteLine("No authors available.");
            return;
        }

        foreach (var author in authors)
        {
            Console.WriteLine($"{author.AuthorName} (ID: {author.AuthorId}) - Books Written: {author.BookCount}");
        }
          
    }

    static async Task SearchByTitle(LibraryService service)
    {
        Console.Write("Enter title: ");
        var title = Console.ReadLine()!;

        var books = await service.SearchByTitle(title);

        foreach (var book in books)
            Console.WriteLine(book);
    }
    static void SortBooksByTitle(LibraryService service)
    {
        var books = service.SortBooksByTitle();
        foreach (var book in books)
            Console.WriteLine(book);
    }
    static void SortBooksByYear(LibraryService service)
    {
        var books = service.SortBooksByYear();
        foreach (var book in books)
            Console.WriteLine(book);
    }

    static void GetAvailableBooks(LibraryService service)
    {
        var books = service.GetAvailableBooks();
        foreach (var book in books)
            Console.WriteLine(book);
    }
    static async Task SearchByISBN(LibraryService service)
    {
        Console.Write("Enter ISBN: ");
        var isbn = Console.ReadLine()!;

        var book = await service.SearchByISBN(isbn);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
        }
        else
        {
            Console.WriteLine(book);
        }
    }
    static async Task SearchBooksByAuthor(LibraryService service)
    {
        Console.Write("Enter author name: ");
        var author = Console.ReadLine()!;

        var books = await service.SearchBooksByAuthor(author);

        foreach (var book in books)
            Console.WriteLine(book);
    }

    static void UpdateAvailability(LibraryService service)
    {
        Console.Write("Enter Book ID: ");
        int id = int.Parse(Console.ReadLine()!);

        Console.Write("Set Available? (true/false): ");
        bool status = bool.Parse(Console.ReadLine()!);

        service.UpdateAvailability(id, status);
        Console.WriteLine("Availability updated.");
    }

    static void DeleteBook(LibraryService service)
    {
        Console.Write("Enter Book ID: ");
        int id = int.Parse(Console.ReadLine()!);

        service.DeleteBook(id);
        Console.WriteLine("Book deleted.");
    }
}