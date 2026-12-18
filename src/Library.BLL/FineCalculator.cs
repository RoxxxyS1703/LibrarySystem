namespace Library.BLL;

/// <summary>
/// Расчёт штрафа за просрочку возврата книги.
/// Правила: 1 льготный день без штрафа, далее ставка за каждый день,
/// сумма не больше установленного максимума.
/// </summary>
public class FineCalculator
{
    public const int GraceDays = 1;

    public FineCalculator(decimal ratePerDay = 10m, decimal maxFine = 500m)
    {
        if (ratePerDay <= 0)
            throw new ArgumentOutOfRangeException(nameof(ratePerDay), "Ставка должна быть положительной.");
        if (maxFine < ratePerDay)
            throw new ArgumentOutOfRangeException(nameof(maxFine), "Максимальный штраф не может быть меньше дневной ставки.");
        RatePerDay = ratePerDay;
        MaxFine = maxFine;
    }

    public decimal RatePerDay { get; }
    public decimal MaxFine { get; }

    /// <summary>Число полных дней просрочки (0, если книга возвращена вовремя).</summary>
    public int OverdueDays(DateTime dueDate, DateTime returnedAt)
    {
        if (returnedAt < dueDate.AddDays(-365))
            throw new ArgumentException("Дата возврата некорректна.", nameof(returnedAt));
        var days = (returnedAt.Date - dueDate.Date).Days;
        return days > 0 ? days : 0;
    }

    /// <summary>Сумма штрафа с учётом льготного дня и максимума.</summary>
    public decimal Calculate(DateTime dueDate, DateTime returnedAt)
    {
        var overdue = OverdueDays(dueDate, returnedAt);
        if (overdue <= GraceDays)
            return 0m;

        var fine = (overdue - GraceDays) * RatePerDay;
        return fine > MaxFine ? MaxFine : fine;
    }
}
