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
        var databaseUrl = FirstNonEmpty(configuration, "DATABASE_URL", "DATABASE_PRIVATE_URL", "DATABASE_PUBLIC_URL", "POSTGRES_URL");
        if (databaseUrl.Length == 0)
        {
            // Dự phòng: ghép từ các biến PG* của Railway nếu service web có tham chiếu chúng
            var host = (configuration["PGHOST"] ?? "").Trim();
            if (host.Length > 0)
            {
                databaseUrl = $"Host={host};Port={configuration["PGPORT"] ?? "5432"};Database={configuration["PGDATABASE"]};Username={configuration["PGUSER"]};Password={configuration["PGPASSWORD"]};SSL Mode=Prefer;Trust Server Certificate=true";
            }
        }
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
                var names = string.Join(", ", Environment.GetEnvironmentVariables().Keys.Cast<object>()
                    .Select(k => k.ToString()!)
                    .Where(k => k.Contains("DATABASE") || k.Contains("POSTGRES") || k.StartsWith("PG") || k.StartsWith("Jwt") || k.StartsWith("Connection"))
                    .OrderBy(k => k));
                throw new InvalidOperationException(
                    "Đang chạy trên Railway nhưng service web KHÔNG đọc được giá trị DATABASE_URL. " +
                    $"Các biến liên quan app thấy được (chỉ tên): [{names}]. " +
                    "Nếu không có DATABASE_URL trong danh sách: biến chưa được Deploy (đang Staged). Nếu có mà vẫn lỗi: giá trị đang rỗng, kiểm tra service Postgres.");
            }

            Console.WriteLine("[DB] Provider: SQL Server (ConnectionStrings:Default)");
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connection));
        }

        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddSingleton<ITokenService, JwtTokenService>();
        return services;
    }

    private static string FirstNonEmpty(IConfiguration configuration, params string[] keys)
    {
        foreach (var key in keys)
        {
            var value = (configuration[key] ?? "").Trim().Trim('"', '\'');
            if (value.Length > 0) return value;
        }
        return "";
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
