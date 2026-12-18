using Microsoft.EntityFrameworkCore;

namespace Library.DAL;

/// <summary>Generic Repository: общая реализация CRUD поверх EF Core.</summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly LibraryDbContext Db;
    protected readonly DbSet<T> Set;

    public Repository(LibraryDbContext db)
    {
        Db = db;
        Set = db.Set<T>();
    }

    public T? GetById(int id) => Set.Find(id);

    public IEnumerable<T> GetAll() => Set.AsNoTracking().ToList();

    public void Add(T entity) => Set.Add(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Delete(int id)
    {
        var entity = Set.Find(id);
        if (entity != null) Set.Remove(entity);
    }

    public async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);

    public Task<List<T>> GetAllAsync() => Set.AsNoTracking().ToListAsync();

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public IEnumerable<T> Find(Func<T, bool> predicate) => Set.Where(predicate).ToList();
}

/// <summary>Репозиторий книг с дополнительными запросами.</summary>
public class BookRepository : Repository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext db) : base(db) { }

    public IEnumerable<Book> SearchByTitle(string text) =>
        Set.Where(b => EF.Functions.Like(b.Title, $"%{text}%")).OrderBy(b => b.Title).ToList();

    public IEnumerable<Book> GetByAuthor(int authorId) =>
        Set.Where(b => b.BookAuthors.Any(ba => ba.AuthorId == authorId)).ToList();

    public int CountAvailableCopies(int bookId) =>
        Db.Copies.Count(c => c.BookId == bookId && c.Status == CopyStatus.Available);
}

/// <summary>Репозиторий читателей.</summary>
public class ReaderRepository : Repository<Reader>, IReaderRepository
{
    public ReaderRepository(LibraryDbContext db) : base(db) { }

    public Reader? GetByEmail(string email) => Set.FirstOrDefault(r => r.Email == email);

    public IEnumerable<Reader> GetDebtors(DateTime now) =>
        Set.Where(r => r.Loans.Any(l => l.ReturnedAt == null && l.DueDate < now)).ToList();
}

/// <summary>Реализация Unit of Work: все репозитории работают с одним контекстом.</summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _db;

    public UnitOfWork(LibraryDbContext db)
    {
        _db = db;
        Books = new BookRepository(db);
        Readers = new ReaderRepository(db);
        Copies = new Repository<BookCopy>(db);
        Loans = new Repository<Loan>(db);
        Fines = new Repository<Fine>(db);
        Users = new Repository<User>(db);
    }

    public IBookRepository Books { get; }
    public IReaderRepository Readers { get; }
    public IRepository<BookCopy> Copies { get; }
    public IRepository<Loan> Loans { get; }
    public IRepository<Fine> Fines { get; }
    public IRepository<User> Users { get; }

    public int SaveChanges() => _db.SaveChanges();

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();

    public void Dispose()
    {
        _db.Dispose();
        GC.SuppressFinalize(this);
    }
}
