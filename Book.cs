using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class BookNotAvailableException : LibraryException
    {
        public BookNotAvailableException(string message) : base(message)
        {

        }
    
}
    internal class Book
    {
        public int Id { get; }
        public string Title { get; }
        public string Author { get; }
        public int Year { get; }
        public string Genre { get; }
        public bool IsAvailable { get; set; }

        public Book(int id, string title, string author, int year, string genre)
        {
            if (year > DateTime.Now.Year)
            {
                throw new LibraryException("year не может быть в будущем.");
            }

            Year = year;

            if (string.IsNullOrEmpty(title))
            {
                throw new LibraryException("title не может быть null или пустым.");
            }

            Title = title;

            if (string.IsNullOrEmpty(author))
            {
                throw new LibraryException("author не может быть null или пустым.");
            }

            Author = author;

            if (string.IsNullOrEmpty(genre))
            {
                throw new LibraryException("genre не может быть null или пустым.");
            }

            Genre = genre;

            if (id <= 0)
            {
                throw new LibraryException("id должен быть положительным.");
            }

            Id = id;
            IsAvailable = true;
        }

        public override string ToString() => $"{Title} by {Author} ({Year}) [{Genre}]";
    }
}

