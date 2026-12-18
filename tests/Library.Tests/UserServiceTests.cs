using Library.BLL;
using Library.DAL;
using Moq;

namespace Library.Tests;

public class UserServiceTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IRepository<User>> _repo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly List<User> _store = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _uow.SetupGet(u => u.Users).Returns(_repo.Object);
        _repo.Setup(r => r.Find(It.IsAny<Func<User, bool>>())).Returns((Func<User, bool> p) => _store.Where(p).ToList());
        _repo.Setup(r => r.GetById(It.IsAny<int>())).Returns((int id) => _store.FirstOrDefault(u => u.Id == id));
        _repo.Setup(r => r.GetAll()).Returns(() => _store);
        _service = new UserService(_uow.Object, _hasher.Object);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new UserService(null!, _hasher.Object));
        Assert.Throws<ArgumentNullException>(() => new UserService(_uow.Object, null!));
    }

    [Fact]
    public void Create_Valid_AddsAndSaves()
    {
        var user = _service.Create("example_user", "hashed_password");

        Assert.Equal("example_user", user.Login);
        Assert.Equal("hashed_password", user.PassHash);
        _repo.Verify(r => r.Add(user), Times.Once);
        _uow.Verify(u => u.SaveChanges(), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ab")]
    [InlineData(null)]
    public void Create_BadLogin_Throws(string? login)
    {
        Assert.Throws<ArgumentException>(() => _service.Create(login!, "hash"));
    }

    [Fact]
    public void Create_TooLongLogin_Throws()
    {
        Assert.Throws<ArgumentException>(() => _service.Create(new string('a', 51), "hash"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_EmptyHash_Throws(string hash)
    {
        Assert.Throws<ArgumentException>(() => _service.Create("ivanov", hash));
    }

    [Fact]
    public void Create_DuplicateLogin_Throws()
    {
        _store.Add(new User { Id = 1, Login = "ivanov" });
        Assert.Throws<BusinessRuleException>(() => _service.Create("ivanov", "hash"));
    }

    [Fact]
    public void Register_HashesPassword()
    {
        _hasher.Setup(h => h.Hash("secret123")).Returns("H");

        var user = _service.Register("petrov", "secret123");

        Assert.Equal("H", user.PassHash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("12345")]
    public void Register_ShortPassword_Throws(string? password)
    {
        Assert.Throws<ArgumentException>(() => _service.Register("petrov", password!));
    }

    [Fact]
    public void Authenticate_ChecksHash()
    {
        _store.Add(new User { Id = 1, Login = "ivanov", PassHash = "H" });
        _hasher.Setup(h => h.Verify("good", "H")).Returns(true);

        Assert.True(_service.Authenticate("ivanov", "good"));
        Assert.False(_service.Authenticate("ivanov", "bad"));
        Assert.False(_service.Authenticate("nobody", "good"));
    }

    [Fact]
    public void GetAll_ReturnsUsers()
    {
        _store.Add(new User { Id = 1, Login = "a1a" });
        Assert.Single(_service.GetAll());
    }

    [Fact]
    public void Get_NotFound_Throws()
    {
        Assert.Throws<NotFoundException>(() => _service.Get(42));
    }

    [Fact]
    public void Update_ChangesLoginAndHash()
    {
        var u = new User { Id = 1, Login = "old", PassHash = "h1" };
        _store.Add(u);

        _service.Update(1, "new_login", "h2");

        Assert.Equal("new_login", u.Login);
        Assert.Equal("h2", u.PassHash);
        _repo.Verify(r => r.Update(u), Times.Once);
    }

    [Fact]
    public void Update_EmptyHash_KeepsOldHash()
    {
        var u = new User { Id = 1, Login = "old", PassHash = "h1" };
        _store.Add(u);

        _service.Update(1, "old", "");

        Assert.Equal("h1", u.PassHash);
    }

    [Fact]
    public void Update_LoginTakenByOther_Throws()
    {
        _store.Add(new User { Id = 1, Login = "first" });
        _store.Add(new User { Id = 2, Login = "second" });
        Assert.Throws<BusinessRuleException>(() => _service.Update(1, "second", "h"));
    }

    [Fact]
    public void Update_NotFound_Throws()
    {
        Assert.Throws<NotFoundException>(() => _service.Update(9, "login", "h"));
    }

    [Fact]
    public void Delete_Existing_Deletes()
    {
        _store.Add(new User { Id = 1, Login = "first" });
        _service.Delete(1);
        _repo.Verify(r => r.Delete(1), Times.Once);
        _uow.Verify(u => u.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Delete_NotFound_Throws()
    {
        Assert.Throws<NotFoundException>(() => _service.Delete(1));
        _repo.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
    }
}
