using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Jantek.FormsApi.Data;
using Jantek.FormsApi.Models;
using Jantek.FormsApi.Services;
using Microsoft.Extensions.Options;

namespace Jantek.FormsApi.Endpoints;

public static class FormEndpoints
{
  public static IEndpointRouteBuilder MapFormEndpoints(this IEndpointRouteBuilder app)
  {
    var group = app.MapGroup("/forms").RequireRateLimiting("forms");

    group.MapPost("/contact", (ContactRequest request, HttpContext http, FormsDbContext db,
            IEmailService email, IOptions<EmailOptions> options, ILoggerFactory loggers) =>
        SubmitAsync("contact", request, options.Value.ContactTo, http, db, email, loggers));

    group.MapPost("/demo", (DemoRequest request, HttpContext http, FormsDbContext db,
            IEmailService email, IOptions<EmailOptions> options, ILoggerFactory loggers) =>
        SubmitAsync("demo", request, options.Value.DemoTo, http, db, email, loggers));

    group.MapPost("/rma", (RmaRequest request, HttpContext http, FormsDbContext db,
            IEmailService email, IOptions<EmailOptions> options, ILoggerFactory loggers) =>
        SubmitAsync("rma", request, options.Value.RmaTo, http, db, email, loggers));

    return app;
  }

  private static async Task<IResult> SubmitAsync<T>(
      string formType, T request, string recipients, HttpContext http,
      FormsDbContext db, IEmailService email, ILoggerFactory loggers)
      where T : class, IFormRequest
  {
    var log = loggers.CreateLogger("FormSubmissions");

    // 1. Honeypot: bots fill the hidden field. Pretend success and store nothing.
    if (!string.IsNullOrWhiteSpace(request.Website))
    {
      log.LogWarning("Honeypot triggered on {FormType} from {Ip}", formType, http.Connection.RemoteIpAddress);
      return Results.Ok(new { message = "Thank you." });
    }

    // 2. Server-side validation
    var results = new List<ValidationResult>();
    if (!Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true))
    {
      var errors = results
          .SelectMany(r => (r.MemberNames.Any() ? r.MemberNames : new[] { "" })
              .Select(member => (Member: member, Message: r.ErrorMessage ?? "Invalid value.")))
          .GroupBy(x => x.Member)
          .ToDictionary(g => g.Key, g => g.Select(x => x.Message).ToArray());

      return Results.ValidationProblem(errors);
    }

    // 3. Save first, so the lead is never lost even if email fails
    var submission = new FormSubmission
    {
      FormType = formType,
      SubmittedUtc = DateTime.UtcNow,
      IpAddress = http.Connection.RemoteIpAddress?.ToString(),
      SenderEmail = request.Email,
      PayloadJson = JsonSerializer.Serialize(request),
    };
    db.FormSubmissions.Add(submission);
    await db.SaveChangesAsync();

    // 4. Email the team
    try
    {
      var body = request.BuildBody()
          + $"{Environment.NewLine}{Environment.NewLine}---{Environment.NewLine}"
          + $"Submission #{submission.Id} | {submission.SubmittedUtc:yyyy-MM-dd HH:mm} UTC | IP {submission.IpAddress}";

      await email.SendAsync(recipients, request.BuildSubject(), body, request.Email, request.GetSenderName());
      submission.EmailSent = true;
    }
    catch (Exception ex)
    {
      log.LogError(ex, "Email failed for {FormType} submission {Id}", formType, submission.Id);
      var message = ex.Message;
      submission.EmailError = message.Length > 1000 ? message[..1000] : message;
    }

    await db.SaveChangesAsync();

    return Results.Ok(new { message = "Thank you. Your request has been received." });
  }
}
