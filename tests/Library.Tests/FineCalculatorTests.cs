using Library.BLL;

namespace Library.Tests;

public class FineCalculatorTests
{
    private static readonly DateTime Due = new(2026, 12, 1);

    [Theory]
    [InlineData(0, 0)]      // вернули в срок
    [InlineData(-3, 0)]     // вернули раньше срока
    [InlineData(1, 0)]      // льготный день — без штрафа
    [InlineData(2, 10)]     // 1 день сверх льготного
    [InlineData(11, 100)]   // 10 дней * 10 руб.
    [InlineData(51, 500)]   // ровно максимум
    [InlineData(200, 500)]  // выше максимума — обрезается
    public void Calculate_ReturnsExpectedFine(int daysLate, decimal expected)
    {
        var calc = new FineCalculator(10m, 500m);
        Assert.Equal(expected, calc.Calculate(Due, Due.AddDays(daysLate)));
    }

    [Fact]
    public void OverdueDays_IgnoresTimeOfDay()
    {
        var calc = new FineCalculator();
        Assert.Equal(3, calc.OverdueDays(Due, Due.AddDays(3).AddHours(23)));
    }

    [Fact]
    public void OverdueDays_ReturnDateTooEarly_Throws()
    {
        var calc = new FineCalculator();
        Assert.Throws<ArgumentException>(() => calc.OverdueDays(Due, Due.AddDays(-400)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_NonPositiveRate_Throws(decimal rate)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new FineCalculator(rate, 100m));
        Assert.Equal("ratePerDay", ex.ParamName);
    }

    [Fact]
    public void Constructor_MaxLessThanRate_Throws()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new FineCalculator(50m, 10m));
        Assert.Equal("maxFine", ex.ParamName);
    }

    [Fact]
    public void Constructor_StoresSettings()
    {
        var calc = new FineCalculator(15m, 300m);
        Assert.Equal(15m, calc.RatePerDay);
        Assert.Equal(300m, calc.MaxFine);
    }
}
