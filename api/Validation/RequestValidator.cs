using System.ComponentModel.DataAnnotations;

namespace Jantek.FormsApi.Validation;

public static class RequestValidator
{
  private const string ModelsNamespace = "Jantek.FormsApi.Models";

  public static Dictionary<string, string[]> Validate(object instance)
  {
    var errors = new Dictionary<string, List<string>>();
    Visit(instance, "", errors);
    return errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
  }

  private static void Visit(object instance, string prefix, Dictionary<string, List<string>> errors)
  {
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(instance, new ValidationContext(instance), results, validateAllProperties: true);

    foreach (var result in results)
    {
      var members = result.MemberNames.Any() ? result.MemberNames : [""];
      foreach (var member in members)
      {
        var key = prefix + Camel(member);
        if (!errors.TryGetValue(key, out var list))
        {
          errors[key] = list = [];
        }
        list.Add(result.ErrorMessage ?? "Invalid value.");
      }
    }

    // Recurse into nested section objects (e.g. ContactRequest.BasicInfo)
    foreach (var property in instance.GetType().GetProperties())
    {
      if (!property.PropertyType.IsClass ||
          property.PropertyType.Namespace != ModelsNamespace ||
          property.GetIndexParameters().Length > 0)
      {
        continue;
      }

      if (property.GetValue(instance) is { } child)
      {
        Visit(child, prefix + Camel(property.Name) + ".", errors);
      }
    }
  }

  private static string Camel(string name) =>
      string.IsNullOrEmpty(name) ? name : char.ToLowerInvariant(name[0]) + name[1..];
}
