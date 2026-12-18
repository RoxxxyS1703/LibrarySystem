namespace Lab2.Interfaces;

// ---------- Задание 4. Интерфейсы и зависимости ----------

/// <summary>Способ оплаты.</summary>
public interface IPayable
{
    void Pay(decimal amount);
}

public class CreditCard : IPayable
{
    private readonly string _number;
    public CreditCard(string number) => _number = number;
    public void Pay(decimal amount) => Console.WriteLine($"Оплата картой {_number}: {amount:F2} руб.");
}

public class Cash : IPayable
{
    public void Pay(decimal amount) => Console.WriteLine($"Оплата наличными: {amount:F2} руб.");
}

public static class Payments
{
    /// <summary>Метод зависит от абстракции IPayable, а не от конкретного класса (принцип D из SOLID).</summary>
    public static void ProcessPayment(IPayable method, decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        method.Pay(amount);
    }
}

/// <summary>Журнал сообщений.</summary>
public interface ILogger
{
    void Log(string message);
}

public class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
}

public class FileLogger : ILogger
{
    private readonly string _path;
    public FileLogger(string path) => _path = path;
    public void Log(string message) => File.AppendAllText(_path, $"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
}

public static class Worker
{
    /// <summary>Логгер передаётся снаружи (внедрение зависимости): метод не знает, куда пишется журнал.</summary>
    public static void DoWork(ILogger logger)
    {
        logger.Log("Начало работы");
        logger.Log("Обработка данных...");
        logger.Log("Работа завершена");
    }
}
