namespace Jantek.FormsApi.Options;

public sealed class EmailOptions
{
  public const string SectionName = "Email";

  public string Host { get; set; } = "";
  public int Port { get; set; } = 587;
  public bool UseStartTls { get; set; } = true;
  public string Username { get; set; } = "";
  public string Password { get; set; } = "";

  public string FromAddress { get; set; } = "info@jantek.com";
  public string FromName { get; set; } = "Jantek Electronics";

  public string[] ContactTo { get; set; } = [];
  public string[] DemoTo { get; set; } = [];
  public string[] RmaTo { get; set; } = [];
}
