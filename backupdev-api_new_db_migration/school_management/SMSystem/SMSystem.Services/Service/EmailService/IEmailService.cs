namespace SMSystem.Services.Service.EmailService;

public interface IEmailService
{
    Task SendEmailAsync(EmailRequest emailRequest);
}