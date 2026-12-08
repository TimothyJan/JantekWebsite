using Jantek.FormsApi.Services;
using Jantek.FormsApi.Validation;
using MimeKit;
using System.ComponentModel.DataAnnotations;

namespace Jantek.FormsApi.Models;

public sealed class ContactRequest : IFormRequest
{
  [StringLength(200)]
  public string? Website { get; set; }

  [Required] public BasicInfoSection BasicInfo { get; set; } = new();
  [Required] public TimeAttendanceSection TimeAttendance { get; set; } = new();
  [Required] public AccessControlSection AccessControl { get; set; } = new();

  public FormKind Kind => FormKind.Contact;
  public string Subject => "Mail from \"Contact Us\" page";
  public string SenderEmail => BasicInfo?.Email ?? "";
  public string SenderName => BasicInfo?.Name ?? "";

  public void WriteBody(Services.BodyBuilder body)
  {
    var i = BasicInfo;
    var t = TimeAttendance;
    var a = AccessControl;

    body.Section("Basic Info:")
        .Line("Name (salutation)", i.Salutation)
        .Line("Name", i.Name)
        .Line("Title", i.Title)
        .Line("Company", i.Company)
        .Line("Address", i.Address)
        .Line("City", i.City)
        .Line("State/Province", i.State)
        .Line("Zip/Postal Code", i.Zip)
        .Line("Country", i.Country)
        .Line("Phone", i.Phone)
        .Line("Fax", i.Fax)
        .Line("Email", i.Email)
        .Line("What best describes you?", i.Describes);

    body.Section("Time & Attendance:")
        .Line("How many employees do you want to monitor?", t.EmployeesToMonitor)
        .Line("Which payroll company or software program are you using?", t.PayrollProvider)
        .Line("How many time clocks are you looking for?", t.TimeClocks)
        .Line("How many sites/locations do you have?", t.Sites)
        .List("What type of data collection devices do you plan to use?", t.DataCollectionDevices)
        .Line("Number of users that would need to access the time & attendance software application?", t.SoftwareUsers)
        .Line("What is your company's pay period?", t.PayPeriod)
        .Line("Which SQL server do you use?", t.SqlServer)
        .Line("What platform is the SQL server on?", t.SqlPlatform);

    body.Section("Access Control:")
        .Line("How many doors do you want to control?", a.Doors)
        .Line("Are these doors inside or outside?", a.DoorLocation)
        .Line("How many employees (or card users) do you want to monitor?", a.CardUsers)
        .Line("Do you want a PC-based (control from a PC) or stand-alone system?", a.SystemType)
        .List("Which markets best describe your application?", a.Markets)
        .Line("How would you prefer to be contacted?", a.ContactPreference)
        .Line("Notes/Comments", a.Notes);
  }
}

public sealed class BasicInfoSection
{
  [StringLength(20)] public string? Salutation { get; set; }

  [NotBlank, StringLength(100)] public string Name { get; set; } = "";

  [StringLength(100)] public string? Title { get; set; }

  [NotBlank, StringLength(150)] public string Company { get; set; } = "";

  [StringLength(300)] public string? Address { get; set; }

  [StringLength(100)] public string? City { get; set; }

  [StringLength(100)] public string? State { get; set; }

  [RegularExpression(Patterns.Zip, ErrorMessage = "Enter a valid zip/postal code.")]
  public string? Zip { get; set; }

  [StringLength(60)] public string? Country { get; set; }

  [RegularExpression(Patterns.Phone, ErrorMessage = "Enter a valid phone number.")]
  public string? Phone { get; set; }

  [RegularExpression(Patterns.Phone, ErrorMessage = "Enter a valid fax number.")]
  public string? Fax { get; set; }

  [NotBlank, StringLength(200)]
  [RegularExpression(Patterns.Email, ErrorMessage = "Enter a valid email address.")]
  public string Email { get; set; } = "";

  [StringLength(100)] public string? Describes { get; set; }
}

public sealed class TimeAttendanceSection
{
  [RegularExpression(Patterns.WholeNumber, ErrorMessage = "Enter a whole number.")]
  public string? EmployeesToMonitor { get; set; }

  [StringLength(150)] public string? PayrollProvider { get; set; }

  [RegularExpression(Patterns.WholeNumber, ErrorMessage = "Enter a whole number.")]
  public string? TimeClocks { get; set; }

  [RegularExpression(Patterns.WholeNumber, ErrorMessage = "Enter a whole number.")]
  public string? Sites { get; set; }

  [MaxItems(30)] public List<string>? DataCollectionDevices { get; set; } = [];

  [RegularExpression(Patterns.WholeNumber, ErrorMessage = "Enter a whole number.")]
  public string? SoftwareUsers { get; set; }

  [StringLength(50)] public string? PayPeriod { get; set; }

  [StringLength(100)] public string? SqlServer { get; set; }

  [StringLength(100)] public string? SqlPlatform { get; set; }
}

public sealed class AccessControlSection
{
  [RegularExpression(Patterns.WholeNumber, ErrorMessage = "Enter a whole number.")]
  public string? Doors { get; set; }

  [StringLength(50)] public string? DoorLocation { get; set; }

  [RegularExpression(Patterns.WholeNumber, ErrorMessage = "Enter a whole number.")]
  public string? CardUsers { get; set; }

  [StringLength(50)] public string? SystemType { get; set; }

  [MaxItems(30)] public List<string>? Markets { get; set; } = [];

  [StringLength(50)] public string? ContactPreference { get; set; }

  [StringLength(2000)] public string? Notes { get; set; }
}
