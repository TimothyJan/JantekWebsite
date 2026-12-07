using System.Threading.RateLimiting;
using Jantek.FormsApi.Data;
using Jantek.FormsApi.Endpoints;
using Jantek.FormsApi.Services;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Forms are small. Reject anything over 64 KB (Kestrel for local dev, IIS in production).
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 65536);
builder.Services.Configure<IISServerOptions>(o => o.MaxRequestBodySize = 65536);

builder.Services.AddProblemDetails();

builder.Services.AddDbContext<FormsDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("FormsDb")));

builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailService, EmailService>();

// Rate limit: 10 submissions per 10 minutes per IP address
builder.Services.AddRateLimiter(options =>
{
  options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
  options.AddPolicy("forms", httpContext =>
      RateLimitPartition.GetFixedWindowLimiter(
          httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
          _ => new FixedWindowRateLimiterOptions
          {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(10),
            QueueLimit = 0,
          }));
});

var app = builder.Build();

app.UseExceptionHandler();

// Lets the same URLs work locally (/api/forms/...) and when hosted in IIS under /api
app.UsePathBase("/api");
app.UseRouting();
app.UseRateLimiter();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapFormEndpoints();

app.Run();
