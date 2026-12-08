namespace Jantek.FormsApi.Validation;

public static class Patterns
{
  public const string Email = @"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$";
  public const string Phone = @"^[0-9+().\-\s]{7,40}$";
  public const string Zip = @"^[A-Za-z0-9\s-]{3,20}$";
  public const string WholeNumber = @"^\d{1,6}$";
}
