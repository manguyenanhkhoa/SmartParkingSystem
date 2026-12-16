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
        var databaseUrl = (configuration["DATABASE_URL"] ?? "").Trim().Trim('"', '\'');
        var connection = configuration.GetConnectionString("Default");
        var onRailway = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RAILWAY_ENVIRONMENT_NAME"));

        if (databaseUrl.Length > 0)
        {
            string npgsql;
            if (databaseUrl.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
                databaseUrl.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            {
                npgsql = ToNpgsql(databaseUrl);
            }
            else if (databaseUrl.Contains("Host=", StringComparison.OrdinalIgnoreCase))
            {
                npgsql = databaseUrl;
            }
            else
            {
                // Chỉ in 12 ký tự đầu để biết giá trị sai kiểu gì (vd "${{Postgres." = chưa resolve được biến tham chiếu)
                var hint = databaseUrl.Length > 12 ? databaseUrl[..12] + "..." : databaseUrl;
                throw new InvalidOperationException(
                    $"DATABASE_URL có định dạng không hợp lệ (bắt đầu bằng '{hint}'). Phải là postgresql://user:pass@host:port/db. " +
                    "Nếu thấy '${{' nghĩa là biến tham chiếu chưa resolve: kiểm tra tên service Postgres.");
            }

            // DateTime.Now (Kind=Local) trong code cũ: cho phép Npgsql ghi vào cột "timestamp without time zone"
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
            Console.WriteLine("[DB] Provider: PostgreSQL (DATABASE_URL)");
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(npgsql));
        }
        else
        {
            if (onRailway)
            {
                throw new InvalidOperationException(
                    "Đang chạy trên Railway nhưng service web KHÔNG đọc được biến DATABASE_URL. " +
                    "Vào service web > Variables, thêm DATABASE_URL = ${{Postgres.DATABASE_URL}} rồi Deploy lại.");
            }

            Console.WriteLine("[DB] Provider: SQL Server (ConnectionStrings:Default)");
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
