namespace WebAPI.BackgroundTasks;

public class TimedWorker(ILogger<TimedWorker> logger) : BackgroundService
{
    private readonly ILogger<TimedWorker> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation($"Worker running {DateTime.Now}");
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}