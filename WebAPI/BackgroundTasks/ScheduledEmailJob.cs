using Application.Interfaces;
using Quartz;

namespace WebAPI.BackgroundTasks;

public class ScheduledEmailJob(IEmailSender emailSender, IConfiguration config, ILogger<ScheduledEmailJob> logger) : IJob
{
    private readonly IEmailSender _emailSender = emailSender;
    private readonly IConfiguration _config = config;
    private readonly ILogger<ScheduledEmailJob> _logger = logger;

    public async Task Execute(IJobExecutionContext context)
    {
        var to = _config["ScheduledEmail:To"]!;

        try
        {
            await _emailSender.SendEmailAsync(to, "Доброе утро!", "Это письмо отправлено автоматически в 4:00.");
            _logger.LogInformation($"Scheduled email sent to {to} {DateTime.Now}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Scheduled email not sent to {to}");
        }
    }
}