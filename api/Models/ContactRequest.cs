using System.ComponentModel.DataAnnotations;

namespace Jantek.FormsApi.Models;

public class ContactRequest : IFormRequest
{
  [StringLength(20)] public string? Salutation { get; set; }
  [Required, StringLength(100)] public string Name { get; set; } = "";
  [StringLength(100)] public string? Title { get; set; }
  [Required, StringLength(150)] public string Company { get; set; } = "";
  [StringLength(300)] public string? Address { get; set; }
  [StringLength(100)] public string? City { get; set; }
  [StringLength(100)] public string? State { get; set; }
  [StringLength(20)] public string? PostalCode { get; set; }
  [StringLength(60)] public string? Country { get; set; }
  [StringLength(40)] public string? Phone { get; set; }
  [StringLength(40)] public string? Fax { get; set; }
  [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
  [StringLength(100)] public string? Describes { get; set; }

  // Placeholders for steps 2 and 3 of the form (adjust when those steps are defined)
  [StringLength(2000)] public string? TimeAttendanceDetails { get; set; }
  [StringLength(2000)] public string? AccessControlDetails { get; set; }

  // Honeypot
  [StringLength(200)] public string? Website { get; set; }

  public string? GetSenderName() => Name;

  public string BuildSubject() =>
      $"[Jantek Website] Contact Us - {FormText.OneLine(Name)} ({FormText.OneLine(Company)})";

  public string BuildBody() => string.Join(Environment.NewLine, new[]
  {
        "New CONTACT US request from the Jantek website",
        "",
        FormText.Line("Name", $"{Salutation} {Name}".Trim()),
        FormText.Line("Title", Title),
        FormText.Line("Company", Company),
        FormText.Line("Address", Address),
        FormText.Line("City", City),
        FormText.Line("State/Province", State),
        FormText.Line("Zip/Postal Code", PostalCode),
        FormText.Line("Country", Country),
        FormText.Line("Phone", Phone),
        FormText.Line("Fax", Fax),
        FormText.Line("Email", Email),
        FormText.Line("Describes", Describes),
        "",
        "Time & Attendance:",
        string.IsNullOrWhiteSpace(TimeAttendanceDetails) ? "-" : TimeAttendanceDetails.Trim(),
        "",
        "Access Control:",
        string.IsNullOrWhiteSpace(AccessControlDetails) ? "-" : AccessControlDetails.Trim(),
    });
}
