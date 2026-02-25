using System;
using System.Collections.Generic;
using System.Text;


    namespace LibraryManagementSystem.Exceptions
    {
        public class LibraryException : Exception
        {
            public LibraryException(string message) : base(message)
            {
            }
        }
    }

