using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Mail;

namespace Jantek.FormsApi.Services;

public interface IEmailService
{
  Task SendAsync(string recipients, string subject, string body, string? replyToEmail, string? replyToName);
}

public class EmailService(IOptions<EmailOptions> options) : IEmailService
{
  private readonly EmailOptions _o = options.Value;

  public async Task SendAsync(string recipients, string subject, string body, string? replyToEmail, string? replyToName)
  {
    var message = new MimeMessage();
    message.From.Add(new MailboxAddress(_o.FromName, _o.FromAddress));

    foreach (var address in recipients.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
      message.To.Add(MailboxAddress.Parse(address));
    }

    // Replies go to the visitor, but the message is always sent from our own address
    if (!string.IsNullOrWhiteSpace(replyToEmail) && MailboxAddress.TryParse(replyToEmail, out var replyTo))
    {
      message.ReplyTo.Add(new MailboxAddress(replyToName ?? "", replyTo.Address));
    }

    message.Subject = subject;

    // Plain text only, so visitor input can never become HTML in the email
    message.Body = new TextPart("plain") { Text = body };

    using var client = new SmtpClient();
    await client.ConnectAsync(
        _o.Host,
        _o.Port,
        _o.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

    if (!string.IsNullOrWhiteSpace(_o.Username))
    {
      await client.AuthenticateAsync(_o.Username, _o.Password);
    }

    await client.SendAsync(message);
    await client.DisconnectAsync(true);
  }
}
