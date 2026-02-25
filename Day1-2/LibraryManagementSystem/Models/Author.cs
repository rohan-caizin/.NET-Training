namespace LibraryManagementSystem.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string? Name { get; set; } 
        public string? Email { get; set; } 
        public DateOnly DateOfBirth { get; set; }

        public override string ToString()
        {       // Add validation for id dob null
            var age = DateTime.Now.Year - DateOfBirth.Year;

            return $"Author: {Name} (ID: {Id}), Email: {Email}, Age: {age}";
        }
    }
}