using System.Diagnostics;
using Library.BLL;
using Library.DAL;
using Moq;

namespace Library.Tests;

public class CatalogServiceTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IBookRepository> _books = new();
    private readonly CatalogService _service;

    public CatalogServiceTests()
    {
        _uow.SetupGet(u => u.Books).Returns(_books.Object);
        _books.Setup(b => b.CountAvailableCopies(It.IsAny<int>())).Returns(2);
        _service = new CatalogService(_uow.Object);
    }

    [Fact]
    public void Constructor_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new CatalogService(null!));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Search_Empty_ReturnsAll(string? text)
    {
        _books.Setup(b => b.GetAll()).Returns(new[] { new Book { Id = 1, Title = "A" }, new Book { Id = 2, Title = "B" } });

        var result = _service.Search(text);

        Assert.Equal(2, result.Count);
        Assert.All(result, r => Assert.Equal(2, r.AvailableCopies));
        _books.Verify(b => b.SearchByTitle(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Search_Text_UsesRepositoryAndTrims()
    {
        _books.Setup(b => b.SearchByTitle("код")).Returns(new[] { new Book { Id = 2, Title = "Чистый код", Isbn = "978", Year = 2022 } });

        var result = _service.Search("  код ");

        Assert.Equal(new BookInfo(2, "Чистый код", "978", 2022, 2), Assert.Single(result));
    }

    [Fact]
    public void Search_TooShort_Throws() =>
        Assert.Throws<ArgumentException>(() => _service.Search("к"));

    [Fact]
    public void Get_Existing_ReturnsInfo()
    {
        _books.Setup(b => b.GetById(5)).Returns(new Book { Id = 5, Title = "Война и мир" });
        Assert.Equal("Война и мир", _service.Get(5).Title);
    }

    [Fact]
    public void Get_Missing_Throws() =>
        Assert.Throws<NotFoundException>(() => _service.Get(5));
}

/// <summary>Простая проверка производительности расчёта штрафов.</summary>
public class PerformanceTests
{
    [Fact]
    public void FineCalculator_MillionCalculations_UnderOneSecond()
    {
        var calc = new FineCalculator();
        var due = new DateTime(2026, 12, 1);
        var sw = Stopwatch.StartNew();
        decimal sum = 0;
        for (var i = 0; i < 1_000_000; i++)
            sum += calc.Calculate(due, due.AddDays(i % 60));
        sw.Stop();

        Assert.True(sum > 0);
        Assert.True(sw.ElapsedMilliseconds < 1000, $"Слишком медленно: {sw.ElapsedMilliseconds} мс");
    }
}
