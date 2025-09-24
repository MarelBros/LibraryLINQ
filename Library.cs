namespace ConsoleApp13
{
    internal class LibraryException : Exception
    {
        public LibraryException(string message) : base(message)
        {

        }
    }
    internal class Library
    {
        private List<Book> Books;
        private List<Reader> Readers;

        public Library()
        {
            Books = [];
            Readers = [];
        }

        public void AddBook(Book book)
        {
            if (Books.Any(b => book.Id == b.Id))
            {
                throw new LibraryException("Книга с таким ID уже существует.");
            }

            Books.Add(book);
        }

        public void AddReader(Reader reader)
        {
            if (Readers.Any(r => reader.Id == r.Id))
            {
                throw new LibraryException("Читатель с таким ID уже существует.");
            }

            Readers.Add(reader);
        }
        public Book? FindBookById(int id)
        {
            return Books.FirstOrDefault(b => b.Id == id);
        }
        public Reader? FindReaderById(int id)
        {
            return Readers.FirstOrDefault(r => r.Id == id);
        }
        public List<Book> GetBooks()
        {
            return Books;
        }
        public List<Reader> GetReaders()
        {
            return Readers;
        }
        public void AddBooks(List<Book> books)
        {
            foreach (Book book in books)
            {
                AddBook(book);
            }
        }
        public void AddReaders(List<Reader> readers)
        {
            foreach (Reader reader in readers)
            {
                AddReader(reader);
            }
        }
    }
}
