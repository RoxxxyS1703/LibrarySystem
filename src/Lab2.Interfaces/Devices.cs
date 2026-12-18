namespace Lab2.Interfaces;

// ---------- Задание 3. Принцип разделения интерфейсов (ISP) ----------

/// <summary>«Толстый» интерфейс — так делать НЕ надо: принтер вынужден реализовать сканирование и факс.</summary>
public interface IDevice
{
    void Print(string document);
    string Scan();
    void SendFax(string number, string document);
}

/// <summary>Пример нарушения ISP: методы-заглушки, которые бросают исключения.</summary>
public class BadPrinter : IDevice
{
    public void Print(string document) => Console.WriteLine($"[BadPrinter] Печать: {document}");
    public string Scan() => throw new NotSupportedException("принтер не умеет сканировать");
    public void SendFax(string number, string document) => throw new NotSupportedException("принтер не умеет отправлять факс");
}

// Правильный вариант: маленькие интерфейсы под каждую возможность.
public interface IPrinter { void Print(string document); }
public interface IScanner { string Scan(); }
public interface IFax { void SendFax(string number, string document); }

public class Printer : IPrinter
{
    public void Print(string document) => Console.WriteLine($"[Printer] Печать: {document}");
}

public class Scanner : IScanner
{
    public string Scan() => "[Scanner] Документ отсканирован";
}

/// <summary>МФУ реализует только нужные ему интерфейсы — все три.</summary>
public class MultifunctionDevice : IPrinter, IScanner, IFax
{
    public void Print(string document) => Console.WriteLine($"[МФУ] Печать: {document}");
    public string Scan() => "[МФУ] Документ отсканирован";
    public void SendFax(string number, string document) => Console.WriteLine($"[МФУ] Факс на {number}: {document}");
}
