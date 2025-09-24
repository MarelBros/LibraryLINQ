using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new();

            library.AddReaders([
                new(1, "Олег", "oleg@olegov.mail.ru"),
                new(2, "Дима", "super@gmail.com"),
                new(3, "Толя", "newnewnew@yandex.ru"),
                new(4, "Олегов", "olegov@oleg.com"),
                new(5, "Тест", "test@test.com"),
            ]);

           


            library.AddBooks([
    new(1, "Тени прошлого", "Алексей Смирнов", 2019, "Антиутопия"),
    new(2, "Крик ночи", "Мария Петрова", 2020, "Ужасы"),
    new(3, "Звёздный путь", "Иван Иванов", 2021, "Научная фантастика"),
    new(4, "Цвет линий", "Ольга Соколова", 2022, "Искусство и фотография"),
    new(5, "Шёпот мрака", "Алексей Смирнов", 2022, "Ужасы"),
    new(6, "Сила мыслей", "Мария Петрова", 2023, "Саморазвитие"),
    new(7, "Путь к себе", "Иван Иванов", 2023, "Саморазвитие"),
    new(8, "Путеводитель по мирам", "Сергей Орлов", 2023, "Путеводитель"),
    new(9, "История народов", "Сергей Орлов", 2023, "История"),
    new(10, "Космическая одиссея", "Анна Кузнецова", 2024, "Научная фантастика"),
    new(11, "Погоня за ветром дома", "Анна Кузнецова", 2024, "Приключения"),
    new(12, "Дом у озера", "Анна Кузнецова", 2024, "Ужасы"),
    new(13, "Мир грёз", "Алексей Смирнов", 2024, "Магический реализм"),
    new(14, "Королевство теней", "Мария Петрова", 2025, "Фэнтези"),
    new(15, "Лень Заполнять Самому", "Андреев Дмитрий", 2025, "Приключения"),
            ]);

            library.FindReaderById(1)!.BorrowBook(library.FindBookById(2)!);
            library.FindReaderById(1)!.BorrowBook(library.FindBookById(5)!);
            library.FindReaderById(1)!.BorrowBook(library.FindBookById(10)!);
            library.FindReaderById(1)!.BorrowBook(library.FindBookById(15)!);

            var test1 = library.GetBooks().Where(b => b.Genre == "Приключения").OrderBy(b => b.Year).ToList();
            foreach (Book book in test1)
            {
               Console.WriteLine(book);
            }

            var test2 = library.GetBooks().GroupBy(b => b.Genre).Select(g => new { Genre = g.Key, Count = g.Count() }).ToList();
            foreach (var item in test2)
            {
               Console.WriteLine($"{item.Genre}: {item.Count}");
            }
            var test3 = library.GetReaders().Where(r => r.BorrowedBooks.Count > 2).ToList();
            foreach (Reader reader in test3)
            {
                Console.WriteLine(reader);
            }
            var test4 = library.GetBooks().Where(b => b.IsAvailable).ToList();
            foreach (Book book in test4)
            {
                Console.WriteLine(book);
            }
            var maxBorrowedCount = library.GetReaders().Max(r => r.BorrowedBooks.Count);
            var test5 = library.GetReaders().Where(r => r.BorrowedBooks.Count == maxBorrowedCount).ToList();
            foreach (Reader reader in test5)
            {
                Console.WriteLine(reader);
            }
            var test6 = library.GetBooks().Where(b => (DateTime.Now.Year - 5 <= b.Year) && (b.Year <= DateTime.Now.Year)).ToList();

            foreach (Book book in test6)
            {
                Console.WriteLine(book);
            }
            var test7 = library.GetBooks().GroupBy(b => b.Author).Select(g => new { Author = g.Key, Count = g.Count() }).ToList();

            foreach (var item in test7)
            {
                Console.WriteLine($"{item.Author}: {item.Count}");
            }

            var test8 = library.GetReaders().Select(r => r.Email).Distinct().ToList();

            foreach (string email in test8)
            {
                Console.WriteLine(email);
            }

            var test9 = library.GetReaders().Where(r => r.BorrowedBooks.Any()).Select(r => new { r.Name, BorrowedCount = r.BorrowedBooks.Count() }).ToList();

            foreach (var item in test9)
            {
                Console.WriteLine($"{item.Name}: {item.BorrowedCount}");
            }
        }
    }
}