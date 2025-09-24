using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class InvalidEmailException : LibraryException
    {
        public InvalidEmailException(string message) : base(message)
        {

        }
    }
    internal class ReaderLimitExceededException : LibraryException
    {
        public ReaderLimitExceededException(string message) : base(message)
        {

        }
    }
    internal class Reader
    {
        public int Id { get; }
        public string Name { get; }
        public string Email { get; }
        public DateTime RegistrationDate { get; }
        public List<Book> BorrowedBooks { get; }

        public Reader(int id, string name, string email)
        {
            if (!email.Contains('@'))
            {
                throw new InvalidEmailException("email должен содержать '@'.");
            }

            Email = email;

            if (string.IsNullOrEmpty(name))
            {
                throw new LibraryException("name не может быть null или пустым.");
            }

            Name = name;

            if (id <= 0)
            {
                throw new LibraryException("id должен быть положительным.");
            }

            Id = id;
            RegistrationDate = DateTime.Now;
            BorrowedBooks = [];
        }

        public void BorrowBook(Book book)
        {
            if (!book.IsAvailable)
            {
                throw new BookNotAvailableException($"Книга {book.Title} нету.");
            }

            if (BorrowedBooks.Count == 5)
            {
                throw new ReaderLimitExceededException("Не больше 5 книг.");
            }

            BorrowedBooks.Add(book);

            book.IsAvailable = false;
        }
        public void ReturnBook(Book book)
        {
            if (!BorrowedBooks.Contains(book))
            {
                throw new LibraryException("Такой книги нет.");
            }

            BorrowedBooks.Remove(book);

            book.IsAvailable = true;
        }
        public override string ToString() => $"{Name} {Email}";
    }
}
