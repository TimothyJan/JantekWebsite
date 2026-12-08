using Jantek.FormsApi.Models;

namespace Jantek.FormsApi.Services;

/// <summary>Details about the HTTP request, shown in the email footer.</summary>
public sealed record RequestInfo(string PageUrl, string UserAgent, string RemoteIp);

public interface IEmailService
{
  Task SendAsync(IFormRequest request, RequestInfo info);
}
