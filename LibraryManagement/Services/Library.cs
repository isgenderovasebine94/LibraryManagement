using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagement.Models;
using LibraryManagement.Exceptions;

namespace LibraryManagement.Services
{
    public class Library
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public List<User> Users { get; set; } = new List<User>();

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void RemoveBook(Guid bookId)
        {
            Book book = Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                throw new BookNotFoundException("Kitab tapılmadı");

            Books.Remove(book);
        }

        public void RegisterUser(User user)
        {
            Users.Add(user);
        }

        public void BorrowBook(Guid userId, Guid bookId)
        {
            User user = Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                throw new UserNotFoundException("İstifadeçi tapılmadı");

            Book book = Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                throw new BookNotFoundException("Kitab tapılmadı");

            if (!book.IsAvailable)
                throw new InvalidOperationException("Kitab artıq icarededir");

            book.IsAvailable = false;
            user.BorrowedBooks.Add(book);
        }

        public void ReturnBook(Guid userId, Guid bookId)
        {
            User user = Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                throw new UserNotFoundException("İstifadeçi tapılmadı");

            Book book = user.BorrowedBooks.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                throw new BookNotFoundException("Bu kitab istifadeçide yoxdur");

            book.IsAvailable = true;
            user.BorrowedBooks.Remove(book);
        }

        public List<Book> SearchBooks(string keyword)
        {
            return Books
                .Where(b => b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void ListAllBooks()
        {
            foreach (var book in Books)
            {
                Console.WriteLine($"{book.Title} - {(book.IsAvailable ? "Boşdur" : "İcarededir")}");
            }
        }

        public void ListBorrowedBooks()
        {
            foreach (var user in Users)
            {
                foreach (var book in user.BorrowedBooks)
                {
                    Console.WriteLine($"{book.Title} → {user.Name}");
                }
            }
        }
    }
}

