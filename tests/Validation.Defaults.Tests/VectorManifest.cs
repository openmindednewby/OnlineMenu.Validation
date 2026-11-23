using System.Text.Json;

namespace Validation.Defaults.Tests;

internal static class VectorManifest
{
  private const string FileName = "validation-rules.json";

  private static readonly Lazy<JsonElement> Root = new(() =>
    JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, FileName))).RootElement.GetProperty("kinds"));

  public static List<string> Kinds() => Root.Value.EnumerateObject().Select(kind => kind.Name).ToList();

  public static JsonElement[] Vectors(string kind, string group) =>
    Root.Value.GetProperty(kind).GetProperty("vectors").GetProperty(group).EnumerateArray().ToArray();

  public static TheoryData<string, int> Indexes(string group)
  {
    var data = new TheoryData<string, int>();
    foreach (var kind in Kinds())
    {
      for (var index = 0; index < Vectors(kind, group).Length; index++)
        data.Add(kind, index);
    }
    return data;
  }
}
