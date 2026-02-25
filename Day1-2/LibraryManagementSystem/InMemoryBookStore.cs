using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Data
{
    internal class InMemoryLibraryStore
    {
        private readonly Dictionary<int, Book> _books = new();
        private readonly Dictionary<int, Author> _authors = new();

        public void AddAuthor(Author author)
        {
            if (_authors.ContainsKey(author.Id))
                throw new DuplicateEntityException("Author with same Id already exists.");

            _authors[author.Id] = author;
        }

        public Author? GetAuthorById(int id)
        {
            return _authors.TryGetValue(id, out var author) ? author : null;
        }

        public List<AuthorWithBookCount> GetAllAuthorsWithBookCount()
        {
            return _authors.Values
                .GroupJoin(_books.Values,
                    author => author.Id,
                    book => book.Author.Id,
                    (author,books)=> new AuthorWithBookCount
                    {
                        AuthorId = author.Id,
                        AuthorName = author.Name,
                        BookCount = books.Count()
                    }
                ).OrderByDescending(a => a.BookCount)
                .ToList();
        }


        public void AddBook(Book book)
        {
            if (_books.ContainsKey(book.Id))
                throw new DuplicateEntityException("Book with same Id already exists.");

            _books[book.Id] = book;
        }

        public Book? GetById(int id)
        {
            return _books.TryGetValue(id, out var book) ? book : null;
        }

        public async Task<Book?> GetByISBN(string isbn)
        {
            await Task.Delay(1000);
            return _books.Values.FirstOrDefault(b => b.ISBN == isbn);
        }

        public List<Book> GetAllBooks()
        {
            return _books.Values.ToList();
        }

        public async Task<List<Book>> GetByTitle(string title)
        {
            await Task.Delay(1000);
            return _books.Values
                .Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public async Task<List<Book>> GetBooksByAuthor(string authorName)
        {
            await Task.Delay(1000);
            return _books.Values
                .Where(b => b.Author.Name.Equals(authorName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Book> GetAvailableBooks()
        {
            return _books.Values.Where(b=> b.IsAvailable).ToList();
        }

        public List<Book> SortBooksByYear()
        {
            return _books.Values.OrderBy(b => b.PublicationYear).ToList();
        }

        public List<Book> SortBooksByTitle()
        {
            return _books.Values.OrderBy(b => b.Title).ToList();
        }

        public void UpdateBook(Book book)
        {
            if (!_books.ContainsKey(book.Id))
                throw new EntityNotFoundException("Book not found.");

            _books[book.Id] = book;
        }

        public void DeleteBook(int id)
        {
            if (!_books.Remove(id))
                throw new EntityNotFoundException("Book not found.");
        }
    }
}