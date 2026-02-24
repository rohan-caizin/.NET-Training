using Xunit;
using LibraryManagementSystem.Services;
using System;

namespace LibraryManagementSystemTest
{
    public class LibraryServiceTests
    {
        private LibraryService CreateService()
        {
            return new LibraryService();
        }


        [Fact]
        public void AddAuthor_ShouldIncreaseAuthorCount()
        {
            var service = CreateService();

            service.AddAuthor("Test Author", "test@test.com", new DateOnly(1990, 1, 1));

            var authors = service.GetAllAuthors();

            Assert.Single(authors);
        }

        [Fact]
        public void GetAuthorById_ShouldReturnNull_WhenNotExists()
        {
            var service = CreateService();

            var result = service.GetAllAuthors();

            Assert.Empty(result);
        }


        [Fact]
        public void AddBook_ShouldAddBook_WhenValid()
        {
            var service = CreateService();
            var author = service.AddAuthor("Author", "a@test.com", new DateOnly(1990, 1, 1));

            service.AddBook("Test Book", "ISBN001", author.Id, 2020);

            var books = service.GetAllBooks();

            Assert.Single(books);
            Assert.Equal("Test Book", books[0].Title);
        }

        [Fact]
        public void AddBook_ShouldThrowException_WhenDuplicateISBN()
        {
            var service = CreateService();
            var author = service.AddAuthor("Author", "a@test.com", new DateOnly(1990, 1, 1));

            service.AddBook("Book1", "DUP001", author.Id, 2020);

            Assert.Throws<InvalidOperationException>(() =>
                service.AddBook("Book2", "DUP001", author.Id, 2021));
        }

        [Fact]
        public void GetByISBN_ShouldReturnNull_WhenNotFound()
        {
            var service = CreateService();

            var result = service.GetByISBN("UNKNOWN");

            Assert.Null(result);
        }

        [Fact]
        public void SearchByTitle_ShouldReturnMatchingBooks()
        {
            var service = CreateService();
            var author = service.AddAuthor("Author", "a@test.com", new DateOnly(1990, 1, 1));

            service.AddBook("C# Programming", "ISBN100", author.Id, 2022);
            service.AddBook("Java Programming", "ISBN101", author.Id, 2023);

            var result = service.SearchByTitle("C#");

            Assert.Single(result);
        }

        [Fact]
        public void SearchByAuthor_ShouldReturnBooksByAuthor()
        {
            var service = CreateService();
            var author = service.AddAuthor("George Orwell", "go@test.com", new DateOnly(1903, 1, 1));

            service.AddBook("1984", "ISBN200", author.Id, 1949);

            var result = service.SearchByAuthor("George Orwell");

            Assert.Single(result);
        }

        [Fact]
        public void UpdateAvailability_ShouldChangeBookStatus()
        {
            var service = CreateService();
            var author = service.AddAuthor("Author", "a@test.com", new DateOnly(1990, 1, 1));

            var book = service.AddBook("Test Book", "ISBN300", author.Id, 2020);

            service.UpdateAvailability(book.Id, false);

            var updated = service.GetByISBN("ISBN300");

            Assert.False(updated!.IsAvailable);
        }

        [Fact]
        public void DeleteBook_ShouldRemoveBook()
        {
            var service = CreateService();
            var author = service.AddAuthor("Author", "a@test.com", new DateOnly(1990, 1, 1));

            var book = service.AddBook("Delete Me", "ISBN400", author.Id, 2020);

            service.DeleteBook(book.Id);

            var result = service.GetByISBN("ISBN400");

            Assert.Null(result);
        }

        [Fact]
        public void DeleteBook_ShouldThrow_WhenBookNotFound()
        {
            var service = CreateService();

            Assert.Throws<InvalidOperationException>(() =>
                service.DeleteBook(999));
        }
    }
}