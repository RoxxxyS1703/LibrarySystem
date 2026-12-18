using Library.BLL;
using Library.DAL;
using Moq;

namespace Library.Tests;

/// <summary>Тесты бизнес-логики выдачи. База данных заменена mock-объектами (Moq).</summary>
public class LoanServiceTests
{
    private static readonly DateTime Today = new(2026, 12, 10, 12, 0, 0);

    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IReaderRepository> _readers = new();
    private readonly Mock<IRepository<BookCopy>> _copies = new();
    private readonly Mock<IRepository<Loan>> _loans = new();
    private readonly Mock<IRepository<Fine>> _fines = new();
    private readonly Mock<IClock> _clock = new();
    private readonly LoanService _service;

    public LoanServiceTests()
    {
        _uow.SetupGet(u => u.Readers).Returns(_readers.Object);
        _uow.SetupGet(u => u.Copies).Returns(_copies.Object);
        _uow.SetupGet(u => u.Loans).Returns(_loans.Object);
        _uow.SetupGet(u => u.Fines).Returns(_fines.Object);
        _clock.SetupGet(c => c.Now).Returns(Today);
        _loans.Setup(l => l.Find(It.IsAny<Func<Loan, bool>>())).Returns(Array.Empty<Loan>());
        _service = new LoanService(_uow.Object, _clock.Object, new FineCalculator(10m, 500m));
    }

    private void GivenReader(bool blocked = false) =>
        _readers.Setup(r => r.GetById(1)).Returns(new Reader { Id = 1, IsBlocked = blocked });

    private BookCopy GivenCopy(CopyStatus status = CopyStatus.Available)
    {
        var copy = new BookCopy { Id = 7, Status = status };
        _copies.Setup(c => c.GetById(7)).Returns(copy);
        return copy;
    }

    // ---------- конструктор ----------

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        var calc = new FineCalculator();
        Assert.Throws<ArgumentNullException>(() => new LoanService(null!, _clock.Object, calc));
        Assert.Throws<ArgumentNullException>(() => new LoanService(_uow.Object, null!, calc));
        Assert.Throws<ArgumentNullException>(() => new LoanService(_uow.Object, _clock.Object, null!));
    }

    // ---------- IssueBook ----------

    [Fact]
    public void IssueBook_Valid_CreatesLoanAndMarksCopyLoaned()
    {
        GivenReader();
        var copy = GivenCopy();

        var loan = _service.IssueBook(1, 7, 3, 14);

        Assert.Equal(1, loan.ReaderId);
        Assert.Equal(7, loan.CopyId);
        Assert.Equal(3, loan.EmployeeId);
        Assert.Equal(Today, loan.IssuedAt);
        Assert.Equal(new DateTime(2026, 12, 24), loan.DueDate);
        Assert.Equal(CopyStatus.Loaned, copy.Status);
        _loans.Verify(l => l.Add(It.IsAny<Loan>()), Times.Once);
        _copies.Verify(c => c.Update(copy), Times.Once);
        _uow.Verify(u => u.SaveChanges(), Times.Once);
    }

    [Fact]
    public void IssueBook_CountsOnlyThisReadersActiveLoans()
    {
        GivenReader();
        GivenCopy();
        var all = new List<Loan>
        {
            new() { ReaderId = 1, ReturnedAt = null },
            new() { ReaderId = 1, ReturnedAt = Today },
            new() { ReaderId = 2, ReturnedAt = null }
        };
        _loans.Setup(l => l.Find(It.IsAny<Func<Loan, bool>>()))
              .Returns((Func<Loan, bool> p) => all.Where(p));

        var loan = _service.IssueBook(1, 7, 3);

        Assert.Equal(new DateTime(2026, 12, 24), loan.DueDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    public void IssueBook_WrongDays_Throws(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.IssueBook(1, 7, 3, days));
    }

    [Fact]
    public void IssueBook_ReaderNotFound_Throws()
    {
        Assert.Throws<NotFoundException>(() => _service.IssueBook(1, 7, 3));
    }

    [Fact]
    public void IssueBook_ReaderBlocked_Throws()
    {
        GivenReader(blocked: true);
        var ex = Assert.Throws<BusinessRuleException>(() => _service.IssueBook(1, 7, 3));
        Assert.Contains("заблокирован", ex.Message);
    }

    [Fact]
    public void IssueBook_CopyNotFound_Throws()
    {
        GivenReader();
        Assert.Throws<NotFoundException>(() => _service.IssueBook(1, 7, 3));
    }

    [Theory]
    [InlineData(CopyStatus.Loaned)]
    [InlineData(CopyStatus.Reserved)]
    [InlineData(CopyStatus.Lost)]
    public void IssueBook_CopyNotAvailable_Throws(CopyStatus status)
    {
        GivenReader();
        GivenCopy(status);
        Assert.Throws<BusinessRuleException>(() => _service.IssueBook(1, 7, 3));
    }

    [Fact]
    public void IssueBook_LimitReached_Throws()
    {
        GivenReader();
        GivenCopy();
        var five = Enumerable.Range(1, LoanService.MaxActiveLoans).Select(i => new Loan { Id = i, ReaderId = 1 }).ToList();
        _loans.Setup(l => l.Find(It.IsAny<Func<Loan, bool>>())).Returns(five);

        Assert.Throws<BusinessRuleException>(() => _service.IssueBook(1, 7, 3));
        _uow.Verify(u => u.SaveChanges(), Times.Never);
    }

    // ---------- ReturnBook ----------

    [Fact]
    public void ReturnBook_OnTime_NoFine()
    {
        var copy = GivenCopy(CopyStatus.Loaned);
        var loan = new Loan { Id = 5, CopyId = 7, DueDate = Today.Date.AddDays(2) };
        _loans.Setup(l => l.GetById(5)).Returns(loan);

        var fine = _service.ReturnBook(5);

        Assert.Equal(0m, fine);
        Assert.Equal(Today, loan.ReturnedAt);
        Assert.Equal(CopyStatus.Available, copy.Status);
        _fines.Verify(f => f.Add(It.IsAny<Fine>()), Times.Never);
        _uow.Verify(u => u.SaveChanges(), Times.Once);
    }

    [Fact]
    public void ReturnBook_Overdue_CreatesFine()
    {
        GivenCopy(CopyStatus.Loaned);
        var loan = new Loan { Id = 5, CopyId = 7, DueDate = Today.Date.AddDays(-6) };
        _loans.Setup(l => l.GetById(5)).Returns(loan);

        var fine = _service.ReturnBook(5);

        Assert.Equal(50m, fine); // 6 дней - 1 льготный = 5 * 10
        _fines.Verify(f => f.Add(It.Is<Fine>(x => x.LoanId == 5 && x.Amount == 50m)), Times.Once);
    }

    [Fact]
    public void ReturnBook_CopyMissing_StillReturnsLoan()
    {
        var loan = new Loan { Id = 5, CopyId = 99, DueDate = Today.Date };
        _loans.Setup(l => l.GetById(5)).Returns(loan);

        Assert.Equal(0m, _service.ReturnBook(5));
        _copies.Verify(c => c.Update(It.IsAny<BookCopy>()), Times.Never);
    }

    [Fact]
    public void ReturnBook_NotFound_Throws()
    {
        Assert.Throws<NotFoundException>(() => _service.ReturnBook(5));
    }

    [Fact]
    public void ReturnBook_AlreadyReturned_Throws()
    {
        _loans.Setup(l => l.GetById(5)).Returns(new Loan { Id = 5, ReturnedAt = Today });
        Assert.Throws<BusinessRuleException>(() => _service.ReturnBook(5));
    }

    // ---------- Prolong ----------

    [Fact]
    public void Prolong_Valid_MovesDueDate()
    {
        var loan = new Loan { Id = 5, DueDate = Today.Date.AddDays(3) };
        _loans.Setup(l => l.GetById(5)).Returns(loan);

        var due = _service.Prolong(5, 7);

        Assert.Equal(Today.Date.AddDays(10), due);
        Assert.Equal(1, loan.ProlongCount);
        _uow.Verify(u => u.SaveChanges(), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    public void Prolong_WrongDays_Throws(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.Prolong(5, days));
    }

    [Fact]
    public void Prolong_NotFound_Throws()
    {
        Assert.Throws<NotFoundException>(() => _service.Prolong(5));
    }

    [Fact]
    public void Prolong_Returned_Throws()
    {
        _loans.Setup(l => l.GetById(5)).Returns(new Loan { Id = 5, ReturnedAt = Today, DueDate = Today.AddDays(5) });
        Assert.Throws<BusinessRuleException>(() => _service.Prolong(5));
    }

    [Fact]
    public void Prolong_Overdue_Throws()
    {
        _loans.Setup(l => l.GetById(5)).Returns(new Loan { Id = 5, DueDate = Today.Date.AddDays(-1) });
        Assert.Throws<BusinessRuleException>(() => _service.Prolong(5));
    }

    [Fact]
    public void Prolong_LimitReached_Throws()
    {
        _loans.Setup(l => l.GetById(5)).Returns(new Loan { Id = 5, DueDate = Today.Date, ProlongCount = LoanService.MaxProlongations });
        Assert.Throws<BusinessRuleException>(() => _service.Prolong(5));
    }
}
