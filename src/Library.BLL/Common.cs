namespace Library.BLL;

/// <summary>Сущность не найдена (в API превращается в 404).</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>Нарушено правило предметной области (в API превращается в 409).</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>Источник текущего времени. Выделен в интерфейс, чтобы подменять его в тестах.</summary>
public interface IClock
{
    DateTime Now { get; }
}

/// <summary>Системные часы.</summary>
public class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}
