using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace WebAPI.BackgroundTasks;

public class ReportGenerationJob(ApplicationDbContext appDbContext, IConfiguration config) : IJob
{
    private readonly ApplicationDbContext _context = appDbContext;
    private readonly IConfiguration _config = config;

    public async Task Execute(IJobExecutionContext context)
    {
        var count = await _context.Advertisements.CountAsync();
        var total = await _context.Advertisements.SumAsync(x => x.Price);

        var report = new Report
        {
            GeneratedAt = DateTime.UtcNow,
            Summary = $"Amount of advertisements: {count}, total price: {total}"
        };
        _context.Reports.Add(report);

        _context.Emails.Add(new EmailMessage
        {
            To = _config["Admin:Email"]!,
            Subject = "Daily report",
            Body = report.Summary
        });

        await _context.SaveChangesAsync();
    }
}