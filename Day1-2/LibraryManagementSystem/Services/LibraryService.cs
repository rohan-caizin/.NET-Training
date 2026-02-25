using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Exceptions;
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
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Author name cannot be empty.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException("Author email cannot be empty.");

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


        public async Task<Book> AddBook(string title, string isbn, int authorId, int year)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ValidationException("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(isbn))
                throw new ValidationException("ISBN cannot be empty.");

            if (year <= 0)
                throw new ValidationException("Invalid publication year.");

            if (await _store.GetByISBN(isbn) != null)
                throw new DuplicateEntityException("Duplicate ISBN not allowed.");

            var author = _store.GetAuthorById(authorId)
                ?? throw new EntityNotFoundException("Author not found.");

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

        public Task<List<Book>> SearchByTitle(string title)
        {
            return _store.GetByTitle(title);
        }
        public Task<Book?> SearchByISBN(string ISBN)
        {
            return _store.GetByISBN(ISBN);
        }

        public Task<List<Book>> SearchBooksByAuthor(string authorName)
        {
            return _store.GetBooksByAuthor(authorName);
        }
        public List<Book> GetAvailableBooks() {
            return _store.GetAvailableBooks();
        }


        //public Task<Book?> GetByISBN(string isbn)
        //{
        //    return _store.GetByISBN(isbn);
        //}

        public void UpdateBook(int id, string newTitle, int newYear)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                throw new ValidationException("Title cannot be empty.");

            var book = _store.GetById(id)
                ?? throw new EntityNotFoundException("Book not found.");

            book.Title = newTitle;
            book.PublicationYear = newYear;

            _store.UpdateBook(book);
        }

        public void UpdateAvailability(int id, bool status)
        {

            var book = _store.GetById(id)
                ?? throw new EntityNotFoundException("Book not found.");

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