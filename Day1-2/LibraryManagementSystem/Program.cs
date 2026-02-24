using LibraryManagementSystem.Services;
using System;

class Program
{
    static void Main()
    {
        var service = new LibraryService();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n===== Library Management System =====");
            Console.WriteLine("1. Add Author");
            Console.WriteLine("2. Add Book");
            Console.WriteLine("3. View All Books");
            Console.WriteLine("4. View All Authors");
            Console.WriteLine("5. Search by Title");
            Console.WriteLine("6. Search by Author");
            Console.WriteLine("7. Update Availability");
            Console.WriteLine("8. Delete Book");
            Console.WriteLine("9. Search by ISBN");
            Console.WriteLine("10. Exit");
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
                        AddBook(service);
                        break;

                    case "3":
                        ViewBooks(service);
                        break;

                    case "4":
                        ViewAuthors(service);
                        break;

                    case "5":
                        SearchByTitle(service);
                        break;

                    case "6":
                        SearchByAuthor(service);
                        break;

                    case "7":
                        UpdateAvailability(service);
                        break;

                    case "8":
                        DeleteBook(service);
                        break;
                    case "9":
                        SearchByISBN(service);
                        break;
                    case "10":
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

    static void AddBook(LibraryService service)
    {
        Console.Write("Enter Title: ");
        var title = Console.ReadLine()!;

        Console.Write("Enter ISBN: ");
        var isbn = Console.ReadLine()!;

        Console.Write("Enter Author ID: ");
        int authorId = int.Parse(Console.ReadLine()!);

        Console.Write("Enter Publication Year: ");
        int year = int.Parse(Console.ReadLine()!);

        var book = service.AddBook(title, isbn, authorId, year);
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

    static void ViewAuthors(LibraryService service)
    {
        var authors = service.GetAllAuthors();

        if (authors.Count == 0)
        {
            Console.WriteLine("No authors available.");
            return;
        }

        foreach (var author in authors)
            Console.WriteLine(author);
    }

    static void SearchByTitle(LibraryService service)
    {
        Console.Write("Enter title: ");
        var title = Console.ReadLine()!;

        var books = service.SearchByTitle(title);

        foreach (var book in books)
            Console.WriteLine(book);
    }
    static void SearchByISBN(LibraryService service)
    {
        Console.Write("Enter ISBN: ");
        var isbn = Console.ReadLine()!;

        var book = service.SearchByISBN(isbn);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
        }
        else
        {
            Console.WriteLine(book);
        }
    }
    static void SearchByAuthor(LibraryService service)
    {
        Console.Write("Enter author name: ");
        var author = Console.ReadLine()!;

        var books = service.SearchByAuthor(author);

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