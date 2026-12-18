using Library.BLL;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

/// <summary>Тело запроса по заданию: {"Login": "...", "PassHash": "..."}.</summary>
public record UserRequest(string Login, string PassHash);

/// <summary>Регистрация с открытым паролем (хеш считает сервер).</summary>
public record RegisterRequest(string Login, string Password);

/// <summary>Ответ без хеша пароля.</summary>
public record UserResponse(int Id, string Login);

/// <summary>REST API для таблицы User: CRUD по HTTP в формате JSON.</summary>
[ApiController]
[Route("user")]
public class UsersController : ControllerBase
{
    private readonly UserService _users;

    public UsersController(UserService users) => _users = users;

    /// <summary>Список пользователей.</summary>
    [HttpGet]
    public IEnumerable<UserResponse> GetAll() =>
        _users.GetAll().Select(u => new UserResponse(u.Id, u.Login));

    /// <summary>Получить пользователя по id.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<UserResponse> Get(int id)
    {
        var u = _users.Get(id);
        return new UserResponse(u.Id, u.Login);
    }

    /// <summary>Создать пользователя.</summary>
    [HttpPost]
    public ActionResult<UserResponse> Create(UserRequest request)
    {
        var u = _users.Create(request.Login, request.PassHash);
        return CreatedAtAction(nameof(Get), new { id = u.Id }, new UserResponse(u.Id, u.Login));
    }

    /// <summary>Обновить логин и/или хеш пароля.</summary>
    [HttpPut("{id:int}")]
    public ActionResult<UserResponse> Update(int id, UserRequest request)
    {
        var u = _users.Update(id, request.Login, request.PassHash);
        return new UserResponse(u.Id, u.Login);
    }

    /// <summary>Удалить пользователя.</summary>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        _users.Delete(id);
        return NoContent();
    }

    /// <summary>Регистрация по паролю (PBKDF2).</summary>
    [HttpPost("register")]
    public ActionResult<UserResponse> Register(RegisterRequest request)
    {
        var u = _users.Register(request.Login, request.Password);
        return CreatedAtAction(nameof(Get), new { id = u.Id }, new UserResponse(u.Id, u.Login));
    }

    /// <summary>Проверка логина и пароля.</summary>
    [HttpPost("login")]
    public IActionResult Login(RegisterRequest request) =>
        _users.Authenticate(request.Login, request.Password)
            ? Ok(new { authenticated = true })
            : Unauthorized(new { authenticated = false });
}
