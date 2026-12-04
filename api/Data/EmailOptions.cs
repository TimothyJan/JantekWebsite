namespace Jantek.FormsApi.Services;

public class EmailOptions
{
  public string Host { get; set; } = "";
  public int Port { get; set; } = 587;
  public bool UseStartTls { get; set; } = true;
  public string? Username { get; set; }
  public string? Password { get; set; }

  /// <summary>Must be an address your mail server allows you to send from.</summary>
  public string FromAddress { get; set; } = "";
  public string FromName { get; set; } = "Jantek Website";

  /// <summary>One or more addresses separated by ; or ,</summary>
  public string ContactTo { get; set; } = "";
  public string DemoTo { get; set; } = "";
  public string RmaTo { get; set; } = "";
}
