namespace Jantek.FormsApi.Data;

public class FormSubmission
{
  public int Id { get; set; }
  public string FormType { get; set; } = "";          // contact | demo | rma
  public DateTime SubmittedUtc { get; set; }
  public string? IpAddress { get; set; }
  public string? SenderEmail { get; set; }
  public string PayloadJson { get; set; } = "";       // full copy of what was submitted
  public bool EmailSent { get; set; }
  public string? EmailError { get; set; }             // filled in if sending failed
}
