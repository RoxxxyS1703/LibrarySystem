namespace Library.DAL;

/// <summary>Обобщённый интерфейс репозитория: базовые CRUD-операции над сущностью.</summary>
public interface IRepository<T> where T : class
{
    T? GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);

    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task AddAsync(T entity);

    /// <summary>Поиск по условию.</summary>
    IEnumerable<T> Find(Func<T, bool> predicate);
}

/// <summary>Специализированный репозиторий книг.</summary>
public interface IBookRepository : IRepository<Book>
{
    IEnumerable<Book> SearchByTitle(string text);
    IEnumerable<Book> GetByAuthor(int authorId);
    int CountAvailableCopies(int bookId);
}

/// <summary>Специализированный репозиторий читателей.</summary>
public interface IReaderRepository : IRepository<Reader>
{
    Reader? GetByEmail(string email);
    IEnumerable<Reader> GetDebtors(DateTime now);
}

/// <summary>Единица работы: общий контекст и одно сохранение для нескольких репозиториев.</summary>
public interface IUnitOfWork : IDisposable
{
    IBookRepository Books { get; }
    IReaderRepository Readers { get; }
    IRepository<BookCopy> Copies { get; }
    IRepository<Loan> Loans { get; }
    IRepository<Fine> Fines { get; }
    IRepository<User> Users { get; }
    int SaveChanges();
    Task<int> SaveChangesAsync();
}
