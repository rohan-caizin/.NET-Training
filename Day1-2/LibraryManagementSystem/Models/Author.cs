namespace LibraryManagementSystem.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }

        public override string ToString()
        {
            var age = DateTime.Now.Year - DateOfBirth.Year;

            return $"Author: {Name} (ID: {Id}), Email: {Email}, Age: {age}";
        }
    }
}