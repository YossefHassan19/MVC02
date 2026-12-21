using MVC02.MailHelpers;

namespace MVC02.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);
    }
}
