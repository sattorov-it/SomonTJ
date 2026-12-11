using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.BackgroundTasks;

public class EmailSenderWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<EmailSenderWorker> logger) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<EmailSenderWorker> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                var emails = await db.Emails.Where(x => !x.IsSent).ToListAsync(stoppingToken);

                foreach (var email in emails)
                {
                    try
                    {
                        await emailSender.SendEmailAsync(email.To, email.Subject, email.Body);
                        email.IsSent = true;
                        await db.SaveChangesAsync(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Email {email.Id} not sent");
                    }
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}