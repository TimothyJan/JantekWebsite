using System.ComponentModel.DataAnnotations;

namespace Jantek.FormsApi.Models;

public class DemoRequest : IFormRequest
{
  [Required, RegularExpression("^(Yes|No)$", ErrorMessage = "Please choose Yes or No.")]
  public string IsClient { get; set; } = "";

  [Required, StringLength(150)] public string CompanyName { get; set; } = "";
  [StringLength(100)] public string? FirstName { get; set; }
  [StringLength(100)] public string? LastName { get; set; }
  [Required, StringLength(100)] public string Role { get; set; } = "";
  [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
  [StringLength(20)] public string? Employees { get; set; }
  [Required, StringLength(20)] public string ZipCode { get; set; } = "";
  [Required, StringLength(40)] public string Phone { get; set; } = "";
  [Required, StringLength(3000)] public string Comments { get; set; } = "";
  public bool Subscribe { get; set; }

  // Honeypot
  [StringLength(200)] public string? Website { get; set; }

  public string? GetSenderName() => $"{FirstName} {LastName}".Trim();

  public string BuildSubject() =>
      $"[Jantek Website] Demo Request - {FormText.OneLine(CompanyName)}";

  public string BuildBody() => string.Join(Environment.NewLine, new[]
  {
        "New DEMO request from the Jantek website",
        "",
        FormText.Line("Current client", IsClient),
        FormText.Line("Company", CompanyName),
        FormText.Line("Name", $"{FirstName} {LastName}".Trim()),
        FormText.Line("Role", Role),
        FormText.Line("Email", Email),
        FormText.Line("Phone", Phone),
        FormText.Line("Employees", Employees),
        FormText.Line("Zip code", ZipCode),
        FormText.Line("Subscribe to updates", Subscribe ? "Yes" : "No"),
        "",
        "Comments:",
        Comments.Trim(),
    });
}
