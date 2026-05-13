using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ExpensoTrack.Infrastructure.Services;

public interface IEmailNotificationService
{
    Task SendExpenseSubmittedAsync(string managerEmail, string employeeName, decimal amount, string title);
    Task SendExpenseApprovedAsync(string employeeEmail, string title, decimal amount);
    Task SendExpenseRejectedAsync(string employeeEmail, string title, string? reason);
}

public class EmailNotificationService : IEmailNotificationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(IConfiguration configuration, ILogger<EmailNotificationService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task SendExpenseSubmittedAsync(string managerEmail, string employeeName, decimal amount, string title)
    {
        _logger.LogInformation("Email sent to {Email}: New expense '{Title}' ({Amount:C}) submitted by {Employee}",
            managerEmail, title, amount, employeeName);
        // In production, integrate with AWS SES or SendGrid
        return Task.CompletedTask;
    }

    public Task SendExpenseApprovedAsync(string employeeEmail, string title, decimal amount)
    {
        _logger.LogInformation("Email sent to {Email}: Expense '{Title}' ({Amount:C}) has been approved",
            employeeEmail, title, amount);
        return Task.CompletedTask;
    }

    public Task SendExpenseRejectedAsync(string employeeEmail, string title, string? reason)
    {
        _logger.LogInformation("Email sent to {Email}: Expense '{Title}' has been rejected. Reason: {Reason}",
            employeeEmail, title, reason ?? "No reason provided");
        return Task.CompletedTask;
    }
}
