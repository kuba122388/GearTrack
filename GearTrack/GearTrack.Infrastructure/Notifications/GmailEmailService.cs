using System;
using System.Collections.Generic;
using System.Text;
using GearTrack.Application.Common.Interfaces;
using System.Net;
using System.Net.Mail;

namespace GearTrack.Infrastructure.Notifications;

public class GmailEmailService : IEmailService
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var client = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            // Użyj "Hasła aplikacji" wygenerowanego w koncie Google, nie zwykłego hasła!
            Credentials = new NetworkCredential("twoj-mail@gmail.com", "twoje-haslo-aplikacji")
        };

        var mailMessage = new MailMessage("twoj-mail@gmail.com", to, subject, body);
        await client.SendMailAsync(mailMessage);
    }
}