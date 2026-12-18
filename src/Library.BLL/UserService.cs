using System.Security.Cryptography;
using Library.DAL;

namespace Library.BLL;

/// <summary>Хеширование паролей.</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

/// <summary>PBKDF2 (SHA-256, 100 000 итераций, соль 16 байт). Формат: итерации.соль.хеш (Base64).</summary>
public class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    public string Hash(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Пароль пустой.", nameof(password));
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public bool Verify(string password, string hash)
    {
        var parts = hash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations))
            return false;
        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}

/// <summary>Бизнес-логика учётных записей (CRUD + регистрация и вход).</summary>
public class UserService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;

    public UserService(IUnitOfWork uow, IPasswordHasher hasher)
    {
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
    }

    public IEnumerable<User> GetAll() => _uow.Users.GetAll();

    public User Get(int id) =>
        _uow.Users.GetById(id) ?? throw new NotFoundException($"Пользователь {id} не найден.");

    /// <summary>Создать пользователя с готовым хешем пароля (формат запроса из задания).</summary>
    public User Create(string login, string passHash)
    {
        ValidateLogin(login);
        if (string.IsNullOrWhiteSpace(passHash))
            throw new ArgumentException("PassHash не задан.", nameof(passHash));
        if (_uow.Users.Find(u => u.Login == login).Any())
            throw new BusinessRuleException($"Логин «{login}» уже занят.");

        var user = new User { Login = login, PassHash = passHash };
        _uow.Users.Add(user);
        _uow.SaveChanges();
        return user;
    }

    /// <summary>Регистрация по открытому паролю: сервис сам считает хеш.</summary>
    public User Register(string login, string password)
    {
        if (password is null || password.Length < 6)
            throw new ArgumentException("Пароль должен быть не короче 6 символов.", nameof(password));
        return Create(login, _hasher.Hash(password));
    }

    public bool Authenticate(string login, string password)
    {
        var user = _uow.Users.Find(u => u.Login == login).FirstOrDefault();
        return user != null && _hasher.Verify(password, user.PassHash);
    }

    public User Update(int id, string login, string passHash)
    {
        ValidateLogin(login);
        var user = Get(id);
        if (_uow.Users.Find(u => u.Login == login && u.Id != id).Any())
            throw new BusinessRuleException($"Логин «{login}» уже занят.");

        user.Login = login;
        if (!string.IsNullOrWhiteSpace(passHash))
            user.PassHash = passHash;
        _uow.Users.Update(user);
        _uow.SaveChanges();
        return user;
    }

    public void Delete(int id)
    {
        Get(id);
        _uow.Users.Delete(id);
        _uow.SaveChanges();
    }

    private static void ValidateLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login) || login.Length < 3 || login.Length > 50)
            throw new ArgumentException("Логин должен содержать от 3 до 50 символов.", nameof(login));
    }
}
