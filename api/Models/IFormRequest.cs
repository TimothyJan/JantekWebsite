namespace Jantek.FormsApi.Models;

public interface IFormRequest
{
  /// <summary>Honeypot field. Real visitors never fill it in.</summary>
  string? Website { get; }

  string? Email { get; }

  string? GetSenderName();
  string BuildSubject();
  string BuildBody();
}
