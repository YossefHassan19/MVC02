using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MVC02.MailHelpers;
using MVC02.Services.Interfaces;
using MailKit;
using IMailService = MVC02.Services.Interfaces.IMailService;

namespace MVC02.Services.Classes
{
    public class MailService : IMailService
    {
        public async Task SendEmailAsync(Email email)
        {

            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress("Gym System", "yossef,hassan678@gmail.com"));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            // Mail Server => Google
            //Protocol => smtp

            // Open Connection With smtp
            using var smtp = new SmtpClient();
           
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("yossef.hassan678@gmail.com", "gpbsmgpejohzdmpq");
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);

        }
    }
}
