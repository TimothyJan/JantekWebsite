using Jantek.FormsApi.Models;
using Jantek.FormsApi.Options;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Globalization;

namespace Jantek.FormsApi.Services;

public sealed class EmailService(IOptions<EmailOptions> options) : IEmailService
{
  private readonly EmailOptions _options = options.Value;

  public async Task SendAsync(IFormRequest request, RequestInfo info)
  {
    var recipients = request.Kind switch
    {
      FormKind.Contact => _options.ContactTo,
      FormKind.Demo => _options.DemoTo,
      FormKind.Rma => _options.RmaTo,
      _ => []
    };

    if (recipients.Length == 0)
    {
      throw new InvalidOperationException($"No recipients are configured for {request.Kind} forms.");
    }

    var body = new BodyBuilder();
    request.WriteBody(body);
    AddFooter(body, info);

    var message = new MimeMessage();
    message.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
    foreach (var recipient in recipients)
    {
      message.To.Add(MailboxAddress.Parse(recipient));
    }

    // Reply-To is the visitor, so "Reply" in Outlook answers the lead directly
    if (MailboxAddress.TryParse(request.SenderEmail, out var visitor))
    {
      var name = request.SenderName.Replace('\r', ' ').Replace('\n', ' ').Trim();
      message.ReplyTo.Add(new MailboxAddress(name, visitor.Address));
    }

    message.Subject = request.Subject;
    message.Body = new TextPart("plain") { Text = body.ToString() };

    using var client = new SmtpClient { Timeout = 20_000 };
    await client.ConnectAsync(
        _options.Host,
        _options.Port,
        _options.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

    if (!string.IsNullOrWhiteSpace(_options.Username))
    {
      await client.AuthenticateAsync(_options.Username, _options.Password);
    }

    await client.SendAsync(message);
    await client.DisconnectAsync(true);
  }

  private static void AddFooter(BodyBuilder body, RequestInfo info)
  {
    var now = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, PacificTime());

    body.Section("Submission Details:")
        .Line("Date", now.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture))
        .Line("Time", now.ToString("h:mm tt", CultureInfo.InvariantCulture))
        .Line("Page URL", info.PageUrl)
        .Line("User Agent", info.UserAgent)
        .Line("Remote IP", info.RemoteIp);
  }

  private static TimeZoneInfo PacificTime()
  {
    try
    {
      return TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"); // Windows
    }
    catch (TimeZoneNotFoundException)
    {
      return TimeZoneInfo.FindSystemTimeZoneById("America/Los_Angeles"); // Linux/macOS
    }
  }
}
