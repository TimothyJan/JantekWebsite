using Jantek.FormsApi.Models;
using Jantek.FormsApi.Services;
using Jantek.FormsApi.Validation;

namespace Jantek.FormsApi.Endpoints;

public static class FormEndpoints
{
  public static IEndpointRouteBuilder MapFormEndpoints(this IEndpointRouteBuilder app)
  {
    var group = app.MapGroup("/forms").RequireRateLimiting("forms");

    group.MapPost("/contact", (ContactRequest request, HttpContext http, IEmailService email, ILoggerFactory logs) =>
        HandleAsync(request, http, email, logs));

    group.MapPost("/demo", (DemoRequest request, HttpContext http, IEmailService email, ILoggerFactory logs) =>
        HandleAsync(request, http, email, logs));

    group.MapPost("/rma", (RmaRequest request, HttpContext http, IEmailService email, ILoggerFactory logs) =>
        HandleAsync(request, http, email, logs));

    return app;
  }

  private static async Task<IResult> HandleAsync<T>(
      T request, HttpContext http, IEmailService email, ILoggerFactory logs)
      where T : class, IFormRequest
  {
    // Honeypot: bots fill the hidden field. Pretend it worked and send nothing.
    if (!string.IsNullOrWhiteSpace(request.Website))
    {
      return Results.Ok(new { success = true });
    }

    var errors = RequestValidator.Validate(request);
    if (errors.Count > 0)
    {
      return Results.ValidationProblem(errors);
    }

    var info = new RequestInfo(
        PageUrl: Limit(FirstNonEmpty(http.Request.Headers.Referer.ToString(), http.Request.Headers.Origin.ToString())),
        UserAgent: Limit(http.Request.Headers.UserAgent.ToString()),
        RemoteIp: http.Connection.RemoteIpAddress?.ToString() ?? "");

    try
    {
      await email.SendAsync(request, info);
      return Results.Ok(new { success = true });
    }
    catch (Exception ex)
    {
      // No database, so the log is the only record of a failed send. No visitor data is logged.
      logs.CreateLogger("Jantek.FormsApi.Forms")
          .LogError(ex, "Failed to send {Kind} form email (IP {Ip})", request.Kind, info.RemoteIp);

      return Results.Problem(
          title: "We could not send your message. Please try again or call us at +1 (626) 350-4198.",
          statusCode: StatusCodes.Status500InternalServerError);
    }
  }

  private static string FirstNonEmpty(string first, string second) =>
      string.IsNullOrWhiteSpace(first) ? second : first;

  private static string Limit(string value) =>
      (value.Length > 500 ? value[..500] : value).Replace('\r', ' ').Replace('\n', ' ');
}
