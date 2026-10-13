using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Tests;

public static class TestDb
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
}

public sealed class NullNotifier : IRealtimeNotifier
{
    public Task SlotChangedAsync(string slotCode, string status) => Task.CompletedTask;
}

public sealed class FakeTokens : ITokenService
{
    public (string Token, DateTime ExpiresAt) CreateAccessToken(AppUser user, IEnumerable<string> roles)
        => ("test-token", DateTime.UtcNow.AddMinutes(5));

    public string CreateRefreshToken() => Guid.NewGuid().ToString("N");
}
