using System.ComponentModel.DataAnnotations;

namespace Jantek.FormsApi.Models;

public class RmaRequest : IFormRequest
{
  [Required, StringLength(100)] public string Name { get; set; } = "";
  [Required, StringLength(150)] public string Company { get; set; } = "";
  [Required, StringLength(300)] public string Address { get; set; } = "";
  [Required, StringLength(100)] public string City { get; set; } = "";
  [Required, StringLength(100)] public string State { get; set; } = "";
  [Required, StringLength(60)] public string Country { get; set; } = "";
  [StringLength(40)] public string? Phone { get; set; }
  [StringLength(40)] public string? Fax { get; set; }
  [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
  [StringLength(100)] public string? Describe { get; set; }
  [StringLength(100)] public string? TerminalType { get; set; }

  // The page uses a multi-select, so Angular sends an array
  [MaxLength(10)] public List<string>? ConnectionType { get; set; }

  [StringLength(300)] public string? ExternalDevices { get; set; }
  [Required, StringLength(100)] public string SoftwareVersion { get; set; } = "";
  [StringLength(10)] public string? ReproduceError { get; set; }
  [StringLength(500)] public string? How { get; set; }
  [Required, StringLength(4000)] public string ProblemDescription { get; set; } = "";
  [StringLength(50)] public string? PreferredContact { get; set; }

  // Honeypot
  [StringLength(200)] public string? Website { get; set; }

  public string? GetSenderName() => Name;

  public string BuildSubject() =>
      $"[Jantek Website] RMA Request - {FormText.OneLine(Company)}";

  public string BuildBody() => string.Join(Environment.NewLine, new[]
  {
        "New RMA request from the Jantek website",
        "",
        FormText.Line("Name", Name),
        FormText.Line("Company", Company),
        FormText.Line("Address", Address),
        FormText.Line("City", City),
        FormText.Line("State/Province", State),
        FormText.Line("Country", Country),
        FormText.Line("Phone", Phone),
        FormText.Line("Fax", Fax),
        FormText.Line("Email", Email),
        FormText.Line("Describes", Describe),
        "",
        FormText.Line("Terminal type", TerminalType),
        FormText.Line("Connection type", ConnectionType is { Count: > 0 } ? string.Join(", ", ConnectionType) : null),
        FormText.Line("External devices", ExternalDevices),
        FormText.Line("Software version", SoftwareVersion),
        FormText.Line("Can reproduce error", ReproduceError),
        FormText.Line("If so, how", How),
        FormText.Line("Preferred contact", PreferredContact),
        "",
        "Problem description:",
        ProblemDescription.Trim(),
    });
}
