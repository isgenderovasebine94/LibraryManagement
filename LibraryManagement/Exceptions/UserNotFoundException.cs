using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Exceptions
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string message) : base(message)
        {

        }
    }
}
