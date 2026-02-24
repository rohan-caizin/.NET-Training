using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.DTOs
{
    public class AuthorWithBookCount
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public int BookCount { get; set; }
    }
}
