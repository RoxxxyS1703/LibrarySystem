using Microsoft.EntityFrameworkCore;

namespace Library.DAL;

/// <summary>Контекст базы данных библиотеки (Entity Framework Core).</summary>
public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
    public DbSet<BookCopy> Copies => Set<BookCopy>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<LibraryCard> Cards => Set<LibraryCard>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Fine> Fines => Set<Fine>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<BookAuthor>().HasKey(x => new { x.BookId, x.AuthorId });
        b.Entity<Book>().HasIndex(x => x.Isbn).IsUnique();
        b.Entity<BookCopy>().HasIndex(x => x.InventoryNumber).IsUnique();
        b.Entity<Reader>().HasOne(r => r.Card).WithOne(c => c.Reader)
            .HasForeignKey<LibraryCard>(c => c.ReaderId);
        b.Entity<LibraryCard>().HasIndex(x => x.Number).IsUnique();
        b.Entity<User>().HasIndex(x => x.Login).IsUnique();
        b.Entity<Fine>().Property(x => x.Amount).HasConversion<double>();
    }
}
