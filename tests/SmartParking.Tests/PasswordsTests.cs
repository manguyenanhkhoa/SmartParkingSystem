using SmartParking.Application.Common;
using Xunit;

namespace SmartParking.Tests;

public class PasswordsTests
{
    [Fact]
    public void Hash_then_verify_succeeds()
    {
        var hash = Passwords.Hash("Admin@123");
        Assert.True(Passwords.Verify("Admin@123", hash));
    }

    [Fact]
    public void Verify_fails_for_wrong_password()
    {
        var hash = Passwords.Hash("Admin@123");
        Assert.False(Passwords.Verify("khac", hash));
    }

    [Fact]
    public void Hash_uses_random_salt()
    {
        Assert.NotEqual(Passwords.Hash("abc123"), Passwords.Hash("abc123"));
    }

    [Fact]
    public void Verify_rejects_malformed_hash()
    {
        Assert.False(Passwords.Verify("abc123", "khong-phai-hash"));
    }
}
