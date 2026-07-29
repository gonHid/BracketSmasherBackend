using BracketSmasherBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace BracketSmasherBackend.Services;

public class NotificationWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationWorker> _logger;
    private readonly PushNotificationService _push;


    public NotificationWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<NotificationWorker> logger,
        PushNotificationService push)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _push = push;
    }


    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "NotificationWorker iniciado.");


        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope =
                    _scopeFactory.CreateScope();


                var db =
                    scope.ServiceProvider
                        .GetRequiredService<AppDbContext>();


                var watcher =
                    scope.ServiceProvider
                        .GetRequiredService<StartGgWatcher>();


                var devices =
                    await db.Devices
                        .ToListAsync(stoppingToken);


                foreach (var device in devices)
                {
                    if (!device.PushToken.StartsWith(
                            "ExponentPushToken"))
                    {
                        _logger.LogWarning(
                            "Token inválido para Player {Player}",
                            device.PlayerId);

                        continue;
                    }


                    var setId =
                        await watcher.CheckDeviceAsync(
                            device,
                            stoppingToken);


                    if (setId == null)
                        continue;


                    await _push.SendMatchNotificationAsync(
                        device,
                        stoppingToken);


                    device.LastNotifiedSetId = setId;


                    await db.SaveChangesAsync(
                        stoppingToken);


                    _logger.LogInformation(
                        "Notificación enviada a Player {Player} Set {SetId}",
                        device.PlayerId,
                        setId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error NotificationWorker");
            }


            await Task.Delay(
                TimeSpan.FromSeconds(10),
                stoppingToken);
        }
    }
}