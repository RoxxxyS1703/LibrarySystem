using Library.DAL;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests;

/// <summary>Интеграционные тесты репозиториев на SQLite в памяти (ЛР2, часть 2).</summary>
public class RepositoryTests : IDisposable
{
    private readonly SqliteConnection _conn;
    private readonly LibraryDbContext _db;
    private readonly UnitOfWork _uow;

    public RepositoryTests()
    {
        _conn = new SqliteConnection("Data Source=:memory:");
        _conn.Open();
        _db = new LibraryDbContext(new DbContextOptionsBuilder<LibraryDbContext>().UseSqlite(_conn).Options);
        _db.Database.EnsureCreated();
        DbSeeder.Seed(_db);
        _uow = new UnitOfWork(_db);
    }

    public void Dispose()
    {
        _uow.Dispose();
        _conn.Dispose();
    }

    [Fact]
    public void Seed_CreatesBooksAndCopies()
    {
        Assert.Equal(2, _uow.Books.GetAll().Count());
        Assert.Equal(3, _uow.Copies.GetAll().Count());
    }

    [Fact]
    public void Crud_User_Works()
    {
        _uow.Users.Add(new User { Login = "ivanov", PassHash = "h" });
        _uow.SaveChanges();
        var u = _uow.Users.Find(x => x.Login == "ivanov").Single();

        u.PassHash = "h2";
        _uow.Users.Update(u);
        _uow.SaveChanges();
        Assert.Equal("h2", _uow.Users.GetById(u.Id)!.PassHash);

        _uow.Users.Delete(u.Id);
        _uow.Users.Delete(12345); // несуществующий id — без ошибки
        _uow.SaveChanges();
        Assert.Null(_uow.Users.GetById(u.Id));
    }

    [Fact]
    public async Task AsyncMethods_Work()
    {
        await _uow.Users.AddAsync(new User { Login = "async_user", PassHash = "h" });
        await _uow.SaveChangesAsync();
        var all = await _uow.Users.GetAllAsync();
        var u = await _uow.Users.GetByIdAsync(all.Single().Id);
        Assert.Equal("async_user", u!.Login);
    }

    [Fact]
    public void BookRepository_SpecificQueries()
    {
        var found = _uow.Books.SearchByTitle("код").ToList();
        Assert.Single(found);
        Assert.Equal("Чистый код", found[0].Title);

        var authorId = _db.Authors.Single(a => a.FullName.StartsWith("Толстой")).Id;
        Assert.Equal("Война и мир", _uow.Books.GetByAuthor(authorId).Single().Title);
        var war = _uow.Books.SearchByTitle("Война").Single();
        Assert.Equal(2, _uow.Books.CountAvailableCopies(war.Id));
    }

    [Fact]
    public void ReaderRepository_SpecificQueries()
    {
        var reader = _uow.Readers.GetByEmail("ivanov@example.com")!;
        Assert.Equal("LC-000001", _db.Cards.Single(c => c.ReaderId == reader.Id).Number);
        Assert.Empty(_uow.Readers.GetDebtors(new DateTime(2026, 12, 1)));

        _uow.Loans.Add(new Loan
        {
            ReaderId = reader.Id, CopyId = 1, EmployeeId = 1,
            IssuedAt = new DateTime(2026, 11, 1), DueDate = new DateTime(2026, 11, 15)
        });
        _uow.SaveChanges();
        Assert.Single(_uow.Readers.GetDebtors(new DateTime(2026, 12, 1)));
    }
}
