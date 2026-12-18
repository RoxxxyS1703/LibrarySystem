using Library.BLL;
using Library.DAL;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

public record BookResponse(int Id, string Title, string Isbn, int Year, int AvailableCopies);
public record IssueRequest(int ReaderId, int CopyId, int EmployeeId, int Days = 14);
public record LoanResponse(int Id, int ReaderId, int CopyId, DateTime IssuedAt, DateTime DueDate, DateTime? ReturnedAt);

/// <summary>Каталог книг.</summary>
[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public BooksController(IUnitOfWork uow) => _uow = uow;

    /// <summary>Все книги или поиск по названию (?search=...).</summary>
    [HttpGet]
    public IEnumerable<BookResponse> Get([FromQuery] string? search)
    {
        var books = string.IsNullOrWhiteSpace(search) ? _uow.Books.GetAll() : _uow.Books.SearchByTitle(search);
        return books.Select(b => new BookResponse(b.Id, b.Title, b.Isbn, b.Year, _uow.Books.CountAvailableCopies(b.Id)));
    }

    /// <summary>Книга по id.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<BookResponse> Get(int id)
    {
        var b = _uow.Books.GetById(id);
        if (b == null) return NotFound(new { error = $"Книга {id} не найдена." });
        return new BookResponse(b.Id, b.Title, b.Isbn, b.Year, _uow.Books.CountAvailableCopies(b.Id));
    }
}

/// <summary>Выдача и возврат книг.</summary>
[ApiController]
[Route("api/loans")]
public class LoansController : ControllerBase
{
    private readonly LoanService _loans;

    public LoansController(LoanService loans) => _loans = loans;

    /// <summary>Выдать книгу читателю.</summary>
    [HttpPost]
    public ActionResult<LoanResponse> Issue(IssueRequest r)
    {
        var l = _loans.IssueBook(r.ReaderId, r.CopyId, r.EmployeeId, r.Days);
        return Ok(new LoanResponse(l.Id, l.ReaderId, l.CopyId, l.IssuedAt, l.DueDate, l.ReturnedAt));
    }

    /// <summary>Принять книгу, вернуть сумму штрафа.</summary>
    [HttpPost("{id:int}/return")]
    public IActionResult Return(int id) => Ok(new { fine = _loans.ReturnBook(id) });

    /// <summary>Продлить выдачу.</summary>
    [HttpPost("{id:int}/prolong")]
    public IActionResult Prolong(int id, [FromQuery] int days = 7) => Ok(new { dueDate = _loans.Prolong(id, days) });
}
