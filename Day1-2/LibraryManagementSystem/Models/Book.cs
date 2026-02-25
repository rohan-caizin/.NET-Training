namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? ISBN { get; set; } 
        public Author Author { get; set; } = null!;
        public int PublicationYear { get; set; }
        public bool IsAvailable { get; set; } = true;

        public override string ToString()
        {
            return $"[{Id}] '{Title}' by {Author.Name} (ISBN: {ISBN}, Year: {PublicationYear}),IsAvailable: {IsAvailable}";
        }
    }
}