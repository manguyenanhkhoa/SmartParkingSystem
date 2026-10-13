using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;

namespace SmartParking.Web.Services;

public class SensorSimulator : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;

    public SensorSimulator(IServiceScopeFactory scopes)
    {
        _scopes = scopes;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            var interval = 12;
            try
            {
                using var scope = _scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

                var switchSetting = await db.SystemSettings.FirstOrDefaultAsync(s => s.Key == "Sensor.Simulator", stoppingToken);
                var intervalSetting = await db.SystemSettings.FirstOrDefaultAsync(s => s.Key == "Sensor.IntervalSeconds", stoppingToken);
                if (int.TryParse(intervalSetting?.Value, out var seconds) && seconds >= 3) interval = seconds;

                if (switchSetting?.Value == "on")
                {
                    await scope.ServiceProvider.GetRequiredService<ParkingService>().SimulateTickAsync();
                }
            }
            catch (Exception)
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(interval), stoppingToken);
        }
    }
}
