namespace Jantek.FormsApi.Models;

public static class FormText
{
  /// <summary>Removes line breaks so user text can never inject mail headers.</summary>
  public static string OneLine(string? value) =>
      string.IsNullOrWhiteSpace(value)
          ? ""
          : value.Replace("\r", " ").Replace("\n", " ").Trim();

  public static string Line(string label, string? value) =>
      $"{label}: {(string.IsNullOrWhiteSpace(value) ? "-" : value.Trim())}";
}
