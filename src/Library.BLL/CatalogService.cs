using Library.DAL;

namespace Library.BLL;

/// <summary>Краткие сведения о книге для каталога.</summary>
public record BookInfo(int Id, string Title, string Isbn, int Year, int AvailableCopies);

/// <summary>
/// Бизнес-логика каталога. Выделена при рефакторинге (ЛР4): раньше контроллер BooksController
/// сам обращался к репозиторию, теперь слой API зависит только от BLL.
/// </summary>
public class CatalogService
{
    public const int MinSearchLength = 2;
    private readonly IUnitOfWork _uow;

    public CatalogService(IUnitOfWork uow) => _uow = uow ?? throw new ArgumentNullException(nameof(uow));

    /// <summary>Все книги или поиск по части названия (не короче 2 символов).</summary>
    public IReadOnlyList<BookInfo> Search(string? text)
    {
        IEnumerable<Book> books;
        if (string.IsNullOrWhiteSpace(text))
            books = _uow.Books.GetAll();
        else if (text.Trim().Length < MinSearchLength)
            throw new ArgumentException($"Строка поиска должна быть не короче {MinSearchLength} символов.", nameof(text));
        else
            books = _uow.Books.SearchByTitle(text.Trim());

        return books.Select(ToInfo).ToList();
    }

    /// <summary>Книга по идентификатору.</summary>
    public BookInfo Get(int id)
    {
        var book = _uow.Books.GetById(id) ?? throw new NotFoundException($"Книга {id} не найдена.");
        return ToInfo(book);
    }

    private BookInfo ToInfo(Book b) => new(b.Id, b.Title, b.Isbn, b.Year, _uow.Books.CountAvailableCopies(b.Id));
}
