using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
    }
}
