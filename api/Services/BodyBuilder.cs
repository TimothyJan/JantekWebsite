using System.Text;

namespace Jantek.FormsApi.Services;

/// <summary>Builds the plain-text email body in the "Section: / Label: value" layout.</summary>
public sealed class BodyBuilder
{
  private readonly StringBuilder _text = new();

  public BodyBuilder Section(string title)
  {
    if (_text.Length > 0)
    {
      _text.AppendLine();
    }
    _text.AppendLine(title);
    _text.AppendLine();
    return this;
  }

  public BodyBuilder Line(string label, string? value)
  {
    _text.Append(label).Append(": ").AppendLine(Clean(value));
    return this;
  }

  /// <summary>A checkbox group: one selected item per line.</summary>
  public BodyBuilder List(string label, IEnumerable<string>? values)
  {
    var items = (values ?? []).Select(Clean).Where(v => v.Length > 0);
    _text.Append(label).Append(": ").AppendLine(string.Join(Environment.NewLine, items));
    return this;
  }

  public override string ToString() => _text.ToString();

  private static string Clean(string? value) => (value ?? "").Trim();
}
