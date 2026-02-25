using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class ValidationException : LibraryException
    {
        public ValidationException(string message) : base(message)
        {
        }
    }
}