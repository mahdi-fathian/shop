using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace MyApp.Api.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        // In a real application, integrate with SMTP or email service like SendGrid
        _logger.LogInformation("Sending email to {to} with subject {subject}", to, subject);
        // Simulate sending
        await Task.Delay(100); // Simulate async operation
    }
}