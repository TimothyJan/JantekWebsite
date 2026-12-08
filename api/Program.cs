using System.Threading.RateLimiting;
using Jantek.FormsApi.Endpoints;
using Jantek.FormsApi.Options;
using Jantek.FormsApi.Services;

const long MaxBodyBytes = 64 * 1024;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.AddSingleton<IEmailService, EmailService>();

// Request size limit (Kestrel for local runs, IISServerOptions for IIS in-process hosting)
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = MaxBodyBytes);
builder.Services.Configure<IISServerOptions>(o => o.MaxRequestBodySize = MaxBodyBytes);

// 10 submissions per 10 minutes per IP
builder.Services.AddRateLimiter(options =>
{
  options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
  options.AddPolicy("forms", context =>
      RateLimitPartition.GetFixedWindowLimiter(
          context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
          _ => new FixedWindowRateLimiterOptions
          {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(10),
            QueueLimit = 0
          }));
});

// Angular dev server (ng serve) runs on another port, so allow it in Development only
if (builder.Environment.IsDevelopment())
{
  builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
      p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));
}

var app = builder.Build();

app.UsePathBase("/api");
app.UseRouting();

if (app.Environment.IsDevelopment())
{
  app.UseCors();
}

app.UseRateLimiter();

app.MapGet("/health", () => Results.Ok("ok"));
app.MapFormEndpoints();

app.Run();
