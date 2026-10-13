using Microsoft.Extensions.DependencyInjection;
using SmartParking.Application.Services;

namespace SmartParking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuditService>();
        services.AddScoped<AuthService>();
        services.AddScoped<NotificationService>();
        services.AddScoped<ParkingService>();
        services.AddScoped<BookingService>();
        services.AddScoped<PaymentService>();
        services.AddScoped<DashboardService>();
        return services;
    }
}
