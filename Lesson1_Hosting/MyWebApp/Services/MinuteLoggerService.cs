namespace MyWebApp.Services;

// Base class for long-running IHostedService tasks
public class MinuteLoggerService : BackgroundService
{
    private readonly ILogger<MinuteLoggerService> _logger;

    public MinuteLoggerService(ILogger<MinuteLoggerService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Background service is running at: {time}", DateTimeOffset.Now);
            // Wait for 10 seconds for demo purposes, instead of a full minute.
            await Task.Delay(10000, stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Background service is stopping.");
        await base.StopAsync(stoppingToken);
    }
}
