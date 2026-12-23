using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;

namespace AuthentificationDemo.Services;

public class EmailSender(IConfiguration config) : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(config["Smtp:FromName"], config["Smtp:From"]!));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlMessage };

        using var client = new SmtpClient();
        // Mailpit runs on this PC and does not use TLS or a password.
        await client.ConnectAsync(config["Smtp:Host"]!, config.GetValue<int>("Smtp:Port"), SecureSocketOptions.None);
        await client.SendAsync(new SmtpSendRequest(message));
        await client.DisconnectAsync(true);
    }
}
