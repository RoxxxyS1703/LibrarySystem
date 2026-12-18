namespace Library.DAL;

/// <summary>Состояние экземпляра книги в фонде.</summary>
public enum CopyStatus
{
    Available = 0,
    Loaned = 1,
    Reserved = 2,
    Lost = 3
}

/// <summary>Состояние брони.</summary>
public enum ReservationStatus
{
    Active = 0,
    Fulfilled = 1,
    Cancelled = 2
}

/// <summary>Автор книги.</summary>
public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int? BirthYear { get; set; }
    public string? Country { get; set; }
    public List<BookAuthor> BookAuthors { get; set; } = new();
}

/// <summary>Жанр (раздел каталога).</summary>
public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Book> Books { get; set; } = new();
}

/// <summary>Издательство.</summary>
public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? City { get; set; }
    public List<Book> Books { get; set; } = new();
}

/// <summary>Книга (издание) в каталоге.</summary>
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    public int PublisherId { get; set; }
    public Publisher? Publisher { get; set; }
    public List<BookAuthor> BookAuthors { get; set; } = new();
    public List<BookCopy> Copies { get; set; } = new();
}

/// <summary>Связь «многие ко многим» между книгами и авторами.</summary>
public class BookAuthor
{
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}

/// <summary>Физический экземпляр книги с инвентарным номером.</summary>
public class BookCopy
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public string InventoryNumber { get; set; } = string.Empty;
    public CopyStatus Status { get; set; } = CopyStatus.Available;
}

/// <summary>Читатель библиотеки.</summary>
public class Reader
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime RegisteredAt { get; set; }
    public bool IsBlocked { get; set; }
    public LibraryCard? Card { get; set; }
    public List<Loan> Loans { get; set; } = new();
}

/// <summary>Читательский билет (связь 1:1 с читателем).</summary>
public class LibraryCard
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public Reader? Reader { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}

/// <summary>Сотрудник библиотеки (библиотекарь).</summary>
public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public User? User { get; set; }
}

/// <summary>Выдача экземпляра читателю.</summary>
public class Loan
{
    public int Id { get; set; }
    public int CopyId { get; set; }
    public BookCopy? Copy { get; set; }
    public int ReaderId { get; set; }
    public Reader? Reader { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public int ProlongCount { get; set; }
}

/// <summary>Бронирование книги читателем.</summary>
public class Reservation
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int ReaderId { get; set; }
    public Reader? Reader { get; set; }
    public DateTime CreatedAt { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;
}

/// <summary>Штраф за просрочку возврата.</summary>
public class Fine
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public Loan? Loan { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
}

/// <summary>Учётная запись пользователя системы (ЛР2, часть 3).</summary>
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PassHash { get; set; } = string.Empty;
}
