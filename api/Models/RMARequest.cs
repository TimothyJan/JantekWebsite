using System.ComponentModel.DataAnnotations;
using Jantek.FormsApi.Services;
using Jantek.FormsApi.Validation;

namespace Jantek.FormsApi.Models;

public sealed class RmaRequest : IFormRequest
{
  [StringLength(200)]
  public string? Website { get; set; }

  [NotBlank, StringLength(100)] public string Name { get; set; } = "";

  [NotBlank, StringLength(150)] public string Company { get; set; } = "";

  [NotBlank, StringLength(300)] public string Address { get; set; } = "";

  [NotBlank, StringLength(100)] public string City { get; set; } = "";

  [NotBlank, StringLength(100)] public string State { get; set; } = "";

  [NotBlank, StringLength(60)] public string Country { get; set; } = "";

  [RegularExpression(Patterns.Phone, ErrorMessage = "Enter a valid phone number.")]
  public string? Phone { get; set; }

  [RegularExpression(Patterns.Phone, ErrorMessage = "Enter a valid fax number.")]
  public string? Fax { get; set; }

  [NotBlank, StringLength(200)]
  [RegularExpression(Patterns.Email, ErrorMessage = "Enter a valid email address.")]
  public string Email { get; set; } = "";

  [StringLength(100)] public string? Describe { get; set; }

  [StringLength(100)] public string? TerminalType { get; set; }

  [StringLength(100)] public string? ConnectionType { get; set; }

  [StringLength(200)] public string? ExternalDevices { get; set; }

  [NotBlank, StringLength(100)] public string SoftwareVersion { get; set; } = "";

  [StringLength(10)] public string? ReproduceError { get; set; }

  [StringLength(300)] public string? How { get; set; }

  [NotBlank, StringLength(3000)] public string ProblemDescription { get; set; } = "";

  [StringLength(50)] public string? PreferredContact { get; set; }

  public FormKind Kind => FormKind.Rma;
  public string Subject => "Mail from \"Request an RMA\" page";
  public string SenderEmail => Email ?? "";
  public string SenderName => Name ?? "";

  public void WriteBody(Services.BodyBuilder body)
  {
    body.Section("Contact Info:")
        .Line("Name", Name)
        .Line("Company", Company)
        .Line("Address", Address)
        .Line("City", City)
        .Line("State/Province", State)
        .Line("Country", Country)
        .Line("Phone", Phone)
        .Line("Fax", Fax)
        .Line("Email", Email)
        .Line("What best describes you?", Describe);

    body.Section("Equipment:")
        .Line("Terminal Type", TerminalType)
        .Line("Connection Type", ConnectionType)
        .Line("External Devices attached to reader", ExternalDevices)
        .Line("Software Version", SoftwareVersion);

    body.Section("Problem:")
        .Line("Can you reproduce the error?", ReproduceError)
        .Line("If so, How?", How)
        .Line("Problem Description and Notes", ProblemDescription)
        .Line("How would you prefer to be contacted?", PreferredContact);
  }
}
