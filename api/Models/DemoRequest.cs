using System.ComponentModel.DataAnnotations;
using Jantek.FormsApi.Services;
using Jantek.FormsApi.Validation;

namespace Jantek.FormsApi.Models;

public sealed class DemoRequest : IFormRequest
{
  [StringLength(200)]
  public string? Website { get; set; }

  [Required]
  [RegularExpression("^(Yes|No)$", ErrorMessage = "Please select Yes or No.")]
  public string IsClient { get; set; } = "";

  [NotBlank, StringLength(150)] public string CompanyName { get; set; } = "";

  [StringLength(100)] public string? FirstName { get; set; }

  [StringLength(100)] public string? LastName { get; set; }

  [NotBlank, StringLength(100)] public string Role { get; set; } = "";

  [NotBlank, StringLength(200)]
  [RegularExpression(Patterns.Email, ErrorMessage = "Enter a valid email address.")]
  public string Email { get; set; } = "";

  [StringLength(20)] public string? Employees { get; set; }

  [NotBlank]
  [RegularExpression(Patterns.Zip, ErrorMessage = "Enter a valid zip/postal code.")]
  public string ZipCode { get; set; } = "";

  [NotBlank]
  [RegularExpression(Patterns.Phone, ErrorMessage = "Enter a valid phone number.")]
  public string Phone { get; set; } = "";

  [NotBlank, StringLength(2000)] public string Comments { get; set; } = "";

  public bool Subscribe { get; set; }

  public FormKind Kind => FormKind.Demo;
  public string Subject => "Mail from \"Demo\" page";
  public string SenderEmail => Email ?? "";

  public string SenderName
  {
    get
    {
      var name = $"{FirstName} {LastName}".Trim();
      return name.Length > 0 ? name : CompanyName ?? "";
    }
  }

  public void WriteBody(Services.BodyBuilder body)
  {
    body.Section("Demo Request:")
        .Line("Are you a current Jantek client?", IsClient)
        .Line("Company Name", CompanyName)
        .Line("First Name", FirstName)
        .Line("Last Name", LastName)
        .Line("Your role with the company", Role)
        .Line("Work Email", Email)
        .Line("Number of employees", Employees)
        .Line("Company Zip Code", ZipCode)
        .Line("Phone", Phone)
        .Line("Comments", Comments)
        .Line("Subscribe to Jantek email updates", Subscribe ? "Yes" : "No");
  }
}
