namespace Library.DAL;

/// <summary>Начальное заполнение базы демонстрационными данными.</summary>
public static class DbSeeder
{
    public static void Seed(LibraryDbContext db)
    {
        if (db.Books.Any()) return;

        var fiction = new Genre { Name = "Художественная литература" };
        var it = new Genre { Name = "Информационные технологии" };
        var piter = new Publisher { Name = "Питер", City = "Санкт-Петербург" };
        var eksmo = new Publisher { Name = "Эксмо", City = "Москва" };
        var tolstoy = new Author { FullName = "Толстой Лев Николаевич", BirthYear = 1828, Country = "Россия" };
        var martin = new Author { FullName = "Мартин Роберт", BirthYear = 1952, Country = "США" };

        var war = new Book { Title = "Война и мир", Isbn = "978-5-04-116680-9", Year = 2021, Genre = fiction, Publisher = eksmo };
        var clean = new Book { Title = "Чистый код", Isbn = "978-5-4461-0960-9", Year = 2022, Genre = it, Publisher = piter };
        db.AddRange(war, clean);
        db.BookAuthors.AddRange(
            new BookAuthor { Book = war, Author = tolstoy },
            new BookAuthor { Book = clean, Author = martin });
        db.Copies.AddRange(
            new BookCopy { Book = war, InventoryNumber = "INV-0001" },
            new BookCopy { Book = war, InventoryNumber = "INV-0002" },
            new BookCopy { Book = clean, InventoryNumber = "INV-0003" });

        var reader = new Reader
        {
            FullName = "Иванов Иван Иванович",
            Email = "ivanov@example.com",
            RegisteredAt = new DateTime(2026, 9, 1)
        };
        reader.Card = new LibraryCard
        {
            Number = "LC-000001",
            IssuedAt = new DateTime(2026, 9, 1),
            ExpiresAt = new DateTime(2027, 9, 1)
        };
        db.Readers.Add(reader);
        db.Employees.Add(new Employee { FullName = "Петрова Анна Сергеевна", Position = "Библиотекарь" });
        db.SaveChanges();
    }
}
