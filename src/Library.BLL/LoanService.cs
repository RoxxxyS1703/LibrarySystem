using Library.DAL;

namespace Library.BLL;

/// <summary>Бизнес-логика выдачи и возврата книг.</summary>
public class LoanService
{
    public const int MaxActiveLoans = 5;
    public const int MaxLoanDays = 30;
    public const int MaxProlongations = 2;

    private readonly IUnitOfWork _uow;
    private readonly IClock _clock;
    private readonly FineCalculator _fines;

    public LoanService(IUnitOfWork uow, IClock clock, FineCalculator fines)
    {
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _fines = fines ?? throw new ArgumentNullException(nameof(fines));
    }

    /// <summary>Выдать экземпляр книги читателю на заданное число дней.</summary>
    public Loan IssueBook(int readerId, int copyId, int employeeId, int days = 14)
    {
        if (days < 1 || days > MaxLoanDays)
            throw new ArgumentOutOfRangeException(nameof(days), $"Срок выдачи — от 1 до {MaxLoanDays} дней.");

        var reader = _uow.Readers.GetById(readerId)
            ?? throw new NotFoundException($"Читатель {readerId} не найден.");
        if (reader.IsBlocked)
            throw new BusinessRuleException("Читатель заблокирован.");

        var copy = _uow.Copies.GetById(copyId)
            ?? throw new NotFoundException($"Экземпляр {copyId} не найден.");
        if (copy.Status != CopyStatus.Available)
            throw new BusinessRuleException("Экземпляр недоступен для выдачи.");

        var active = _uow.Loans.Find(l => l.ReaderId == readerId && l.ReturnedAt == null).Count();
        if (active >= MaxActiveLoans)
            throw new BusinessRuleException($"У читателя уже {MaxActiveLoans} книг на руках.");

        var now = _clock.Now;
        var loan = new Loan
        {
            ReaderId = readerId,
            CopyId = copyId,
            EmployeeId = employeeId,
            IssuedAt = now,
            DueDate = now.Date.AddDays(days)
        };
        copy.Status = CopyStatus.Loaned;
        _uow.Copies.Update(copy);
        _uow.Loans.Add(loan);
        _uow.SaveChanges();
        return loan;
    }

    /// <summary>Принять книгу. Возвращает сумму штрафа (0, если просрочки нет).</summary>
    public decimal ReturnBook(int loanId)
    {
        var loan = _uow.Loans.GetById(loanId)
            ?? throw new NotFoundException($"Выдача {loanId} не найдена.");
        if (loan.ReturnedAt != null)
            throw new BusinessRuleException("Книга уже возвращена.");

        var now = _clock.Now;
        loan.ReturnedAt = now;
        _uow.Loans.Update(loan);

        var copy = _uow.Copies.GetById(loan.CopyId);
        if (copy != null)
        {
            copy.Status = CopyStatus.Available;
            _uow.Copies.Update(copy);
        }

        var amount = _fines.Calculate(loan.DueDate, now);
        if (amount > 0)
            _uow.Fines.Add(new Fine { LoanId = loan.Id, Amount = amount });

        _uow.SaveChanges();
        return amount;
    }

    /// <summary>Продлить выдачу, если книга не просрочена и лимит продлений не исчерпан.</summary>
    public DateTime Prolong(int loanId, int extraDays = 7)
    {
        if (extraDays < 1 || extraDays > 14)
            throw new ArgumentOutOfRangeException(nameof(extraDays), "Продление — от 1 до 14 дней.");

        var loan = _uow.Loans.GetById(loanId)
            ?? throw new NotFoundException($"Выдача {loanId} не найдена.");
        if (loan.ReturnedAt != null)
            throw new BusinessRuleException("Книга уже возвращена.");
        if (loan.DueDate < _clock.Now.Date)
            throw new BusinessRuleException("Просроченную выдачу продлить нельзя.");
        if (loan.ProlongCount >= MaxProlongations)
            throw new BusinessRuleException("Лимит продлений исчерпан.");

        loan.DueDate = loan.DueDate.AddDays(extraDays);
        loan.ProlongCount++;
        _uow.Loans.Update(loan);
        _uow.SaveChanges();
        return loan.DueDate;
    }
}
