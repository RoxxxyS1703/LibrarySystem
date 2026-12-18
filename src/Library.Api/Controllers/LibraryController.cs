using Library.BLL;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

public record IssueRequest(int ReaderId, int CopyId, int EmployeeId, int Days = 14);
public record LoanResponse(int Id, int ReaderId, int CopyId, DateTime IssuedAt, DateTime DueDate, DateTime? ReturnedAt);

/// <summary>Каталог книг (после рефакторинга работает через CatalogService из слоя BLL).</summary>
[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly CatalogService _catalog;

    public BooksController(CatalogService catalog) => _catalog = catalog;

    /// <summary>Все книги или поиск по названию (?search=...).</summary>
    [HttpGet]
    public IReadOnlyList<BookInfo> Get([FromQuery] string? search) => _catalog.Search(search);

    /// <summary>Книга по id.</summary>
    [HttpGet("{id:int}")]
    public BookInfo Get(int id) => _catalog.Get(id);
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
