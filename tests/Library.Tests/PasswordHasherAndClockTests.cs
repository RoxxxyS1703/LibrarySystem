using Library.BLL;

namespace Library.Tests;

public class PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_ThenVerify_Succeeds()
    {
        var hash = _hasher.Hash("P@ssw0rd");
        Assert.True(_hasher.Verify("P@ssw0rd", hash));
        Assert.False(_hasher.Verify("wrong", hash));
    }

    [Fact]
    public void Hash_UsesRandomSalt()
    {
        Assert.NotEqual(_hasher.Hash("same"), _hasher.Hash("same"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Hash_Empty_Throws(string? password)
    {
        Assert.Throws<ArgumentException>(() => _hasher.Hash(password!));
    }

    [Theory]
    [InlineData("not-a-hash")]
    [InlineData("abc.AAAA.BBBB")]
    public void Verify_MalformedHash_ReturnsFalse(string hash)
    {
        Assert.False(_hasher.Verify("x", hash));
    }
}

public class SystemClockTests
{
    [Fact]
    public void Now_IsCurrentTime()
    {
        var before = DateTime.Now;
        var now = new SystemClock().Now;
        Assert.InRange(now, before.AddSeconds(-1), DateTime.Now.AddSeconds(1));
    }
}
