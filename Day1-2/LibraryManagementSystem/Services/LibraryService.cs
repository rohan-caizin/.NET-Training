using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Services
{
    public class LibraryService
    {
        private readonly InMemoryLibraryStore _store = new();
        private int _bookIdCounter = 1;
        private int _authorIdCounter = 1;

        public Author AddAuthor(string name, string email, DateOnly dob)
        {
            var author = new Author
            {
                Id = _authorIdCounter++,
                Name = name,
                Email = email,
                DateOfBirth = dob
            };

            _store.AddAuthor(author);
            return author;
        }

        public List<AuthorWithBookCount> GetAllAuthorsWithBookCount()
        {
            return _store.GetAllAuthorsWithBookCount();
        }


        public Book AddBook(string title, string isbn, int authorId, int year)
        {
            if (_store.GetByISBN(isbn) != null)
                throw new InvalidOperationException("Duplicate ISBN not allowed.");

            var author = _store.GetAuthorById(authorId)
                ?? throw new InvalidOperationException("Author not found.");

            var book = new Book
            {
                Id = _bookIdCounter++,
                Title = title,
                ISBN = isbn,
                Author = author,
                PublicationYear = year,
                IsAvailable = true
            };

            _store.AddBook(book);
            return book;
        }

        public List<Book> GetAllBooks()
        {
            return _store.GetAllBooks();
        }

        public List<Book> SearchByTitle(string title)
        {
            return _store.GetByTitle(title);
        }
        public Book? SearchByISBN(string ISBN)
        {
            return _store.GetByISBN(ISBN);
        }

        public List<Book> SearchBooksByAuthor(string authorName)
        {
            return _store.GetBooksByAuthor(authorName);
        }
        public List<Book> GetAvailableBooks() {
            return _store.GetAvailableBooks();
        }


        public Book? GetByISBN(string isbn)
        {
            return _store.GetByISBN(isbn);
        }

        public void UpdateBook(int id, string newTitle, int newYear)
        {
            var book = _store.GetById(id)
                ?? throw new InvalidOperationException("Book not found.");

            book.Title = newTitle;
            book.PublicationYear = newYear;

            _store.UpdateBook(book);
        }

        public void UpdateAvailability(int id, bool status)
        {
            var book = _store.GetById(id)
                ?? throw new InvalidOperationException("Book not found.");

            book.IsAvailable = status;

            _store.UpdateBook(book);
        }

        public void DeleteBook(int id)
        {
            _store.DeleteBook(id);
        }

        public List<Book> SortBooksByTitle()
        {
            return _store.SortBooksByTitle();
        }

        public List<Book> SortBooksByYear()
        {
            return _store.SortBooksByYear();
        }
    }
}