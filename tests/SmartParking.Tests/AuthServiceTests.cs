using SmartParking.Application.Services;
using SmartParking.Domain;
using Xunit;

namespace SmartParking.Tests;

public class AuthServiceTests
{
    private static async Task<AuthService> CreateAsync()
    {
        var db = TestDb.Create();
        db.Roles.Add(new Role { Name = RoleNames.Customer });
        await db.SaveChangesAsync();
        return new AuthService(db, new FakeTokens(), new AuditService(db));
    }

    [Fact]
    public async Task Register_then_login_succeeds()
    {
        var auth = await CreateAsync();

        var register = await auth.RegisterAsync("Nguyen Van A", "a@test.vn", "secret123", null);
        var login = await auth.ValidateAsync("A@test.vn", "secret123");

        Assert.True(register.Ok);
        Assert.True(login.Ok);
        Assert.Contains(RoleNames.Customer, AuthService.RolesOf(login.Value!));
    }

    [Fact]
    public async Task Register_rejects_duplicate_email()
    {
        var auth = await CreateAsync();
        await auth.RegisterAsync("A", "a@test.vn", "secret123", null);

        var second = await auth.RegisterAsync("B", "a@test.vn", "secret123", null);

        Assert.False(second.Ok);
    }

    [Fact]
    public async Task Login_fails_with_wrong_password()
    {
        var auth = await CreateAsync();
        await auth.RegisterAsync("A", "a@test.vn", "secret123", null);

        var login = await auth.ValidateAsync("a@test.vn", "sai-mat-khau");

        Assert.False(login.Ok);
    }

    [Fact]
    public async Task Refresh_token_can_only_be_used_once()
    {
        var auth = await CreateAsync();
        var register = await auth.RegisterAsync("A", "a@test.vn", "secret123", null);
        var tokens = await auth.IssueTokensAsync(register.Value!);

        var first = await auth.RefreshAsync(tokens.RefreshToken);
        var second = await auth.RefreshAsync(tokens.RefreshToken);

        Assert.True(first.Ok);
        Assert.False(second.Ok);
    }
}
