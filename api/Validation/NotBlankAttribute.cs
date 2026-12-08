using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace Jantek.FormsApi.Validation;

/// <summary>Required, and whitespace alone does not count.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NotBlankAttribute : ValidationAttribute
{
  public NotBlankAttribute() : base("This field is required.") { }

  public override bool IsValid(object? value) =>
      value is string text && !string.IsNullOrWhiteSpace(text);
}

/// <summary>Caps how many items a list (checkbox group) may contain.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class MaxItemsAttribute(int max) : ValidationAttribute($"No more than {max} items are allowed.")
{
  public override bool IsValid(object? value) =>
      value is not ICollection collection || collection.Count <= max;
}
