using System;
using System.Collections.Generic;
using System.Linq;

namespace SimpleLibrarySystem
{
    // Класс книги
    class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; } = true;

        // Добавлено новое поле для жанра книги
        public string Genre { get; set; }

        public override string ToString()
        {
            // Добавлен жанр в вывод информации о книге
            return $"ID: {Id} | {Title} - {Author} ({Year}) | Жанр: {Genre ?? "Не указан"} | {(IsAvailable ? "Доступна" : "Выдана")}";
        }
    }

    // Класс читателя
    class Reader
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<int> BorrowedBooks { get; set; } = new List<int>();

        // Добавлен номер телефона читателя
        public string PhoneNumber { get; set; }

        public override string ToString()
        {
            //  Добавлен телефон в вывод информации о читателе
            return $"ID: {Id} | {Name} - Тел: {PhoneNumber ?? "Не указан"} - Email: {Email} | Книг на руках: {BorrowedBooks.Count}";
        }
    }

    //  Добавлен новый класс для статистики
    class LibraryStatistics 
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }
        public int TotalReaders { get; set; }
        public int ActiveReaders { get; set; } // читатели с книгами

        public void DisplayStatistics()
        {
            Console.WriteLine("=== Статистика библиотеки ===");
            Console.WriteLine($"Всего книг: {TotalBooks}");
            Console.WriteLine($"Доступно книг: {AvailableBooks}");
            Console.WriteLine($"Выдано книг: {BorrowedBooks}");
            Console.WriteLine($"Всего читателей: {TotalReaders}");
            Console.WriteLine($"Активных читателей: {ActiveReaders}");
        }
    }

    // Главный класс программы
    class Program
    {
        static List<Book> books = new List<Book>();
        static List<Reader> readers = new List<Reader>();
        static int nextBookId = 1;
        static int nextReaderId = 1;

        static void Main(string[] args)
        {
            // Добавляем тестовые данные с обновленными полями
            AddTestData();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Информационная система библиотеки ===\n");
                Console.WriteLine("1. Управление книгами");
                Console.WriteLine("2. Управление читателями");
                Console.WriteLine("3. Выдача книги");
                Console.WriteLine("4. Возврат книги");
                Console.WriteLine("5. Показать все книги");
                Console.WriteLine("6. Показать всех читателей");
                Console.WriteLine("7. Показать выданные книги");
                // Добавлен новый пункт меню
                Console.WriteLine("8. Показать статистику библиотеки"); 
                Console.WriteLine("9. Показать книги по жанру");
                Console.WriteLine("0. Выход\n");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ManageBooks(); break;
                    case "2": ManageReaders(); break;
                    case "3": IssueBook(); break;
                    case "4": ReturnBook(); break;
                    case "5": ShowAllBooks(); break;
                    case "6": ShowAllReaders(); break;
                    case "7": ShowBorrowedBooks(); break;
                    // Добавлены новые case
                    case "8": ShowStatistics(); break;
                    case "9": ShowBooksByGenre(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный выбор! Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddTestData()
        {
            // Обновлены тестовые данные с добавлением жанров и телефонов
            books.Add(new Book { Id = nextBookId++, Title = "Война и мир", Author = "Лев Толстой", Year = 1869, Genre = "Роман" });
            books.Add(new Book { Id = nextBookId++, Title = "Преступление и наказание", Author = "Федор Достоевский", Year = 1866, Genre = "Роман" });
            books.Add(new Book { Id = nextBookId++, Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Genre = "Фантастика" });
            books.Add(new Book { Id = nextBookId++, Title = "Программирование на C#", Author = "Джеффри Рихтер", Year = 2020, Genre = "Учебная литература" }); 

            readers.Add(new Reader { Id = nextReaderId++, Name = "Иван Петров", Email = "ivan@mail.com", PhoneNumber = "+7(999)123-45-67" });
            readers.Add(new Reader { Id = nextReaderId++, Name = "Мария Сидорова", Email = "maria@mail.com", PhoneNumber = "+7(999)765-43-21" });
            readers.Add(new Reader { Id = nextReaderId++, Name = "Алексей Иванов", Email = "alex@mail.com", PhoneNumber = "+7(999)555-55-55" });
        }

        static void ManageBooks()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== УПРАВЛЕНИЕ КНИГАМИ ===\n");
                Console.WriteLine("1. Добавить книгу");
                Console.WriteLine("2. Удалить книгу");
                Console.WriteLine("3. Найти книгу");
                Console.WriteLine("4. Редактировать книгу");
                Console.WriteLine("5. Вернуться в главное меню\n");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddBook(); break;
                    case "2": DeleteBook(); break;
                    case "3": FindBook(); break;
                    case "4": EditBook(); break;
                    case "5": return;
                }
            }
        }

        static void AddBook()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ КНИГИ ===\n");

            Console.Write("Название: ");
            string title = Console.ReadLine();

            Console.Write("Автор: ");
            string author = Console.ReadLine();

            Console.Write("Год издания: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Неверный год! Нажмите любую клавишу...");
                Console.ReadKey();
                return;
            }

            // Добавлен запрос жанра
            Console.Write("Жанр: ");
            string genre = Console.ReadLine();

            books.Add(new Book
            {
                Id = nextBookId++,
                Title = title,
                Author = author,
                Year = year,
                Genre = string.IsNullOrWhiteSpace(genre) ? "Не указан" : genre 
            });

            Console.WriteLine("\nКнига успешно добавлена!");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        // Добавлен новый метод редактирования книги
        static void EditBook()
        {
            Console.Clear();
            Console.WriteLine("=== РЕДАКТИРОВАНИЕ КНИГИ ===\n");
            ShowAllBooks();

            Console.Write("\nВведите ID книги для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID!");
                Console.ReadKey();
                return;
            }

            Book book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                Console.WriteLine("Книга не найдена!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nРедактирование книги: {book.Title}");
            Console.WriteLine("(Оставьте поле пустым, чтобы оставить без изменений)");

            Console.Write($"Новое название ({book.Title}): ");
            string newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle))
                book.Title = newTitle;

            Console.Write($"Новый автор ({book.Author}): ");
            string newAuthor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newAuthor))
                book.Author = newAuthor;

            Console.Write($"Новый год ({book.Year}): ");
            string yearStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(yearStr) && int.TryParse(yearStr, out int newYear))
                book.Year = newYear;

            Console.Write($"Новый жанр ({book.Genre}): ");
            string newGenre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newGenre))
                book.Genre = newGenre;

            Console.WriteLine("\nКнига успешно обновлена!");
            Console.ReadKey();
        }

        static void DeleteBook()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ КНИГИ ===\n");
            ShowAllBooks();

            Console.Write("\nВведите ID книги для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID!");
                Console.ReadKey();
                return;
            }

            Book book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                Console.WriteLine("Книга не найдена!");
                Console.ReadKey();
                return;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine("Нельзя удалить книгу - она выдана читателю!");
                Console.ReadKey();
                return;
            }

            books.Remove(book);
            Console.WriteLine("Книга удалена!");
            Console.ReadKey();
        }

        static void FindBook()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК КНИГИ ===\n");
            Console.Write("Введите название, автора или жанр: "); // добавлен жанр
            string search = Console.ReadLine().ToLower();

            var found = books.Where(b =>
                b.Title.ToLower().Contains(search) ||
                b.Author.ToLower().Contains(search) ||
                (b.Genre != null && b.Genre.ToLower().Contains(search))).ToList(); // добавлен поиск по жанру

            Console.WriteLine($"\nНайдено книг: {found.Count}\n");
            foreach (var book in found)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ManageReaders()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== УПРАВЛЕНИЕ ЧИТАТЕЛЯМИ ===\n");
                Console.WriteLine("1. Добавить читателя");
                Console.WriteLine("2. Удалить читателя");
                Console.WriteLine("3. Найти читателя");
                Console.WriteLine("4. Редактировать читателя");
                Console.WriteLine("5. Вернуться в главное меню\n");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddReader(); break;
                    case "2": DeleteReader(); break;
                    case "3": FindReader(); break;
                    case "4": EditReader(); break;
                    case "5": return;
                }
            }
        }

        static void AddReader()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ ЧИТАТЕЛЯ ===\n");

            Console.Write("Имя: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            // Добавлен запрос телефона
            Console.Write("Номер телефона: "); 
            string phone = Console.ReadLine();

            readers.Add(new Reader
            {
                Id = nextReaderId++,
                Name = name,
                Email = email,
                PhoneNumber = string.IsNullOrWhiteSpace(phone) ? "Не указан" : phone 
            });

            Console.WriteLine("\nЧитатель успешно добавлен!");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        // Добавлен новый метод редактирования читателя
        static void EditReader()
        {
            Console.Clear();
            Console.WriteLine("=== РЕДАКТИРОВАНИЕ ЧИТАТЕЛЯ ===\n");
            ShowAllReaders();

            Console.Write("\nВведите ID читателя для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID!");
                Console.ReadKey();
                return;
            }

            Reader reader = readers.FirstOrDefault(r => r.Id == id);
            if (reader == null)
            {
                Console.WriteLine("Читатель не найден!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nРедактирование читателя: {reader.Name}");
            Console.WriteLine("(Оставьте поле пустым, чтобы оставить без изменений)");

            Console.Write($"Новое имя ({reader.Name}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
                reader.Name = newName;

            Console.Write($"Новый email ({reader.Email}): ");
            string newEmail = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newEmail))
                reader.Email = newEmail;

            Console.Write($"Новый телефон ({reader.PhoneNumber}): ");
            string newPhone = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newPhone))
                reader.PhoneNumber = newPhone;

            Console.WriteLine("\nЧитатель успешно обновлен!");
            Console.ReadKey();
        }

        static void DeleteReader()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ ЧИТАТЕЛЯ ===\n");
            ShowAllReaders();

            Console.Write("\nВведите ID читателя для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID!");
                Console.ReadKey();
                return;
            }

            Reader reader = readers.FirstOrDefault(r => r.Id == id);
            if (reader == null)
            {
                Console.WriteLine("Читатель не найден!");
                Console.ReadKey();
                return;
            }

            if (reader.BorrowedBooks.Count > 0)
            {
                Console.WriteLine("Нельзя удалить читателя - у него есть книги!");
                Console.ReadKey();
                return;
            }

            readers.Remove(reader);
            Console.WriteLine("Читатель удален!");
            Console.ReadKey();
        }

        static void FindReader()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК ЧИТАТЕЛЯ ===\n");
            Console.Write("Введите имя, email или телефон: "); // добавлен телефон
            string search = Console.ReadLine().ToLower();

            var found = readers.Where(r =>
                r.Name.ToLower().Contains(search) ||
                r.Email.ToLower().Contains(search) ||
                (r.PhoneNumber != null && r.PhoneNumber.ToLower().Contains(search))).ToList(); // добавлен поиск по телефону

            Console.WriteLine($"\nНайдено читателей: {found.Count}\n");
            foreach (var reader in found)
            {
                Console.WriteLine(reader);
            }

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void IssueBook()
        {
            Console.Clear();
            Console.WriteLine("=== ВЫДАЧА КНИГИ ===\n");

            // Показываем доступные книги
            Console.WriteLine("Доступные книги:");
            var availableBooks = books.Where(b => b.IsAvailable).ToList();
            if (availableBooks.Count == 0)
            {
                Console.WriteLine("Нет доступных книг!");
                Console.ReadKey();
                return;
            }

            foreach (var book in availableBooks)
            {
                Console.WriteLine(book);
            }

            Console.Write("\nВведите ID книги: ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Неверный ID!");
                Console.ReadKey();
                return;
            }

            Book selectedBook = books.FirstOrDefault(b => b.Id == bookId && b.IsAvailable);
            if (selectedBook == null)
            {
                Console.WriteLine("Книга не найдена или недоступна!");
                Console.ReadKey();
                return;
            }

            // Показываем читателей
            Console.WriteLine("\nЧитатели:");
            foreach (var reader in readers)
            {
                Console.WriteLine(reader);
            }

            Console.Write("\nВведите ID читателя: ");
            if (!int.TryParse(Console.ReadLine(), out int readerId))
            {
                Console.WriteLine("Неверный ID!");
                Console.ReadKey();
                return;
            }

            Reader selectedReader = readers.FirstOrDefault(r => r.Id == readerId);
            if (selectedReader == null)
            {
                Console.WriteLine("Читатель не найден!");
                Console.ReadKey();
                return;
            }

            //  Проверка на максимальное количество книг у читателя
            if (selectedReader.BorrowedBooks.Count >= 5)
            {
                Console.WriteLine("Читатель не может взять больше 5 книг!");
                Console.ReadKey();
                return;
            }

            // Выдаем книгу
            selectedBook.IsAvailable = false;
            selectedReader.BorrowedBooks.Add(selectedBook.Id);

            // Добавлена дата выдачи (имитация)
            DateTime issueDate = DateTime.Now;
            DateTime returnDate = issueDate.AddDays(14);

            Console.WriteLine($"\nКнига '{selectedBook.Title}' выдана читателю {selectedReader.Name}");
            Console.WriteLine($"Дата выдачи: {issueDate.ToShortDateString()}");
            Console.WriteLine($"Дата возврата: {returnDate.ToShortDateString()}");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ReturnBook()
        {
            Console.Clear();
            Console.WriteLine("=== ВОЗВРАТ КНИГИ ===\n");

            // Показываем книги, которые находятся на руках
            Console.WriteLine("Книги на руках:");
            var borrowedBooks = books.Where(b => !b.IsAvailable).ToList();
            if (borrowedBooks.Count == 0)
            {
                Console.WriteLine("Нет выданных книг!");
                Console.ReadKey();
                return;
            }

            foreach (var book in borrowedBooks)
            {
                Reader reader = readers.FirstOrDefault(r => r.BorrowedBooks.Contains(book.Id));
                Console.WriteLine($"{book} - у читателя: {reader?.Name}");
            }

            Console.Write("\nВведите ID книги для возврата: ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Неверный ID!");
                Console.ReadKey();
                return;
            }

            Book returnedBook = books.FirstOrDefault(b => b.Id == bookId && !b.IsAvailable);
            if (returnedBook == null)
            {
                Console.WriteLine("Книга не найдена или не была выдана!");
                Console.ReadKey();
                return;
            }

            // Находим читателя и возвращаем книгу
            Reader borrower = readers.FirstOrDefault(r => r.BorrowedBooks.Contains(bookId));
            if (borrower != null)
            {
                borrower.BorrowedBooks.Remove(bookId);
            }

            returnedBook.IsAvailable = true;

            Console.WriteLine($"\nКнига '{returnedBook.Title}' возвращена!");

            // Добавлено сообщение о спасибе
            if (borrower != null)
            {
                Console.WriteLine($"Спасибо, {borrower.Name}! Ждем вас снова!"); 
            }

            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ShowAllBooks()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ КНИГИ ===\n");

            if (books.Count == 0)
            {
                Console.WriteLine("В библиотеке нет книг");
            }
            else
            {
                //  Сортировка книг по названию
                var sortedBooks = books.OrderBy(b => b.Title).ToList();
                foreach (var book in sortedBooks)
                {
                    Console.WriteLine(book);
                }
            }

            Console.WriteLine($"\nВсего книг: {books.Count}");
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ShowAllReaders()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ ЧИТАТЕЛИ ===\n");

            if (readers.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных читателей");
            }
            else
            {
                // Сортировка читателей по имени
                var sortedReaders = readers.OrderBy(r => r.Name).ToList();
                foreach (var reader in sortedReaders)
                {
                    Console.WriteLine(reader);
                }
            }

            Console.WriteLine($"\nВсего читателей: {readers.Count}");
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ShowBorrowedBooks()
        {
            Console.Clear();
            Console.WriteLine("=== ВЫДАННЫЕ КНИГИ ===\n");

            var borrowed = books.Where(b => !b.IsAvailable).ToList();

            if (borrowed.Count == 0)
            {
                Console.WriteLine("Нет выданных книг");
            }
            else
            {
                foreach (var book in borrowed)
                {
                    Reader reader = readers.FirstOrDefault(r => r.BorrowedBooks.Contains(book.Id));
                    Console.WriteLine($"{book} -> {reader?.Name}");
                }
            }

            Console.WriteLine($"\nВсего выдано: {borrowed.Count}");
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        // Новый метод для показа статистики
        static void ShowStatistics() 
        {
            Console.Clear();

            var stats = new LibraryStatistics
            {
                TotalBooks = books.Count,
                AvailableBooks = books.Count(b => b.IsAvailable),
                BorrowedBooks = books.Count(b => !b.IsAvailable),
                TotalReaders = readers.Count,
                ActiveReaders = readers.Count(r => r.BorrowedBooks.Count > 0)
            };

            stats.DisplayStatistics();

            // Дополнительная статистика
            Console.WriteLine("\n=== ДОПОЛНИТЕЛЬНАЯ ИНФОРМАЦИЯ ===");
            Console.WriteLine($"Среднее количество книг на читателя: {(readers.Count > 0 ? (double)books.Count(b => !b.IsAvailable) / readers.Count : 0):F2}");

            // Самая популярная книга (если есть выданные)
            if (books.Any(b => !b.IsAvailable))
            {
                var popularGenre = books.Where(b => !b.IsAvailable)
                                       .GroupBy(b => b.Genre)
                                       .OrderByDescending(g => g.Count())
                                       .FirstOrDefault();
                if (popularGenre != null)
                {
                    Console.WriteLine($"Самый популярный жанр: {popularGenre.Key} ({popularGenre.Count()} книг на руках)");
                }
            }

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        // Новый метод для показа книг по жанру
        static void ShowBooksByGenre()
        {
            Console.Clear();
            Console.WriteLine("=== КНИГИ ПО ЖАНРАМ ===\n");

            var genres = books.Select(b => b.Genre ?? "Не указан").Distinct().OrderBy(g => g).ToList();

            if (genres.Count == 0)
            {
                Console.WriteLine("Нет доступных жанров");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Доступные жанры:");
            for (int i = 0; i < genres.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {genres[i]}");
            }

            Console.Write("\nВыберите номер жанра: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > genres.Count)
            {
                Console.WriteLine("Неверный выбор!");
                Console.ReadKey();
                return;
            }

            string selectedGenre = genres[choice - 1];
            var booksInGenre = books.Where(b => (b.Genre ?? "Не указан") == selectedGenre)
                                   .OrderBy(b => b.Title)
                                   .ToList();

            Console.WriteLine($"\nКниги в жанре '{selectedGenre}':\n");
            foreach (var book in booksInGenre)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine($"\nВсего книг в жанре: {booksInGenre.Count}");
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}