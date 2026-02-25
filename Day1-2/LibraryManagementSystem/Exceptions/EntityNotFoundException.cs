using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class EntityNotFoundException : LibraryException
    {
        public EntityNotFoundException(string message) : base(message)
        {
        }
    }
}
