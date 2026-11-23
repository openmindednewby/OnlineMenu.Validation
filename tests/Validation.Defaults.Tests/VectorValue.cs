using System.Text.Json;

namespace Validation.Defaults.Tests;

internal static class VectorValue
{
  public static string? Text(JsonElement value)
  {
    if (value.ValueKind != JsonValueKind.Object)
      return value.GetString();
    var prefix = value.TryGetProperty("prefix", out var start) ? start.GetString() : string.Empty;
    var unit = value.GetProperty("repeat").GetString() ?? string.Empty;
    return prefix + string.Concat(Enumerable.Repeat(unit, value.GetProperty("times").GetInt32()));
  }
}
