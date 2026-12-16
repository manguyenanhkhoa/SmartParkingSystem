using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartParking.Application.Abstractions;
using SmartParking.Infrastructure.Persistence;
using SmartParking.Infrastructure.Security;

namespace SmartParking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Railway cấp DATABASE_URL dạng postgresql://user:pass@host:port/db
        var databaseUrl = configuration["DATABASE_URL"];
        var connection = configuration.GetConnectionString("Default");

        if (!string.IsNullOrWhiteSpace(databaseUrl) &&
            (databaseUrl.StartsWith("postgres://") || databaseUrl.StartsWith("postgresql://")))
        {
            // DateTime.Now (Kind=Local) trong code cũ: cho phép Npgsql ghi vào cột "timestamp without time zone"
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(ToNpgsql(databaseUrl)));
        }
        else
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connection));
        }

        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddSingleton<ITokenService, JwtTokenService>();
        return services;
    }

    private static string ToNpgsql(string url)
    {
        var uri = new Uri(url);
        var parts = uri.UserInfo.Split(':', 2);
        var user = Uri.UnescapeDataString(parts[0]);
        var pass = parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : "";
        var db = uri.AbsolutePath.TrimStart('/');
        return $"Host={uri.Host};Port={(uri.Port > 0 ? uri.Port : 5432)};Database={db};Username={user};Password={pass};SSL Mode=Prefer;Trust Server Certificate=true";
    }
}
