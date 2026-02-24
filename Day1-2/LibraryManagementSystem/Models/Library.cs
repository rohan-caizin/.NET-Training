//using System.Linq;

//namespace LibraryManagementSystem.Models
//{
//    public class Library
//    {
//        public string Name { get; set; } = string.Empty;
//        public string Address { get; set; } = string.Empty;

//        public List<Book> Books { get; set; } = new();
//        public List<Author> Authors { get; set; } = new();

//        public int TotalBooks => Books.Count;
//        public int AvailableBooks => Books.Count(b => b.IsAvailable);
//        public int TotalAuthors => Authors.Count;
//    }
//}