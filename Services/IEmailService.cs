using System.Threading.Tasks;

namespace MyApp.Api.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}