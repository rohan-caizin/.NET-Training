using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagementSystem.Exceptions;

namespace LibraryManagementSystem.Exceptions
{
    public class DuplicateEntityException : LibraryException
    {
        public DuplicateEntityException(string message) : base(message)
        {
        }
    }
}
