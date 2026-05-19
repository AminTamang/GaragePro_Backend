using GaragePro.Services.Interfaces;

namespace GaragePro.Services.Implementations;

public class NotificationBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationBackgroundService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

    public NotificationBackgroundService(IServiceProvider serviceProvider, ILogger<NotificationBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Background Service is starting.");

        // Wait a minute before the first run to ensure the app has fully started up
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Notification Background Service is running checks.");

                using (var scope = _serviceProvider.CreateScope())
                {
                    var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
                    
                    // Feature 15: Automatically notify Admin for low stock (<10)
                    await notificationService.CheckLowStockAsync();
                    
                    // Feature 15: Automatically send email reminders for unpaid credits > 1 month
                    await notificationService.SendOverdueCreditRemindersAsync();
                }
                
                _logger.LogInformation("Notification Background Service finished checks successfully. Next run in 24 hours.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred executing notification background checks.");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }

        _logger.LogInformation("Notification Background Service is stopping.");
    }
}
