using Jantek.FormsApi.Services;
using MimeKit;

namespace Jantek.FormsApi.Models;

public enum FormKind
{
  Contact,
  Demo,
  Rma
}

public interface IFormRequest
{
  /// <summary>Honeypot field. Real visitors leave it empty.</summary>
  string? Website { get; }

  FormKind Kind { get; }
  string Subject { get; }

  /// <summary>The visitor. Used as Reply-To so staff can answer directly.</summary>
  string SenderEmail { get; }
  string SenderName { get; }

  /// <summary>Writes the lead sections of the email body.</summary>
  void WriteBody(Services.BodyBuilder body);
}
