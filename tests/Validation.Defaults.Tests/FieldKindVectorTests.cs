using Shouldly;

namespace Validation.Defaults.Tests;

public class FieldKindVectorTests
{
  private const string Valid = "valid";
  private const string Invalid = "invalid";
  private const int MinimumVectors = 3;

  public static TheoryData<string, int> ValidVectors => VectorManifest.Indexes(Valid);

  public static TheoryData<string, int> InvalidVectors => VectorManifest.Indexes(Invalid);

  [Theory]
  [MemberData(nameof(ValidVectors))]
  public void ValidKind_WithValidVector_ReturnsNoCodes(string kind, int index)
  {
    var vector = VectorManifest.Vectors(kind, Valid)[index];

    var codes = FieldKindDispatch.Codes(kind, vector);

    codes.ShouldBeEmpty();
  }

  [Theory]
  [MemberData(nameof(InvalidVectors))]
  public void ValidKind_WithInvalidVector_ReturnsManifestCodes(string kind, int index)
  {
    var vector = VectorManifest.Vectors(kind, Invalid)[index];
    var expected = vector.GetProperty("codes").EnumerateArray().Select(code => code.GetString()).ToList();

    var codes = FieldKindDispatch.Codes(kind, vector.GetProperty("value"));

    codes.ShouldBe(expected);
  }

  [Fact]
  public void Dispatch_WithManifestKinds_CoversEveryKind()
  {
    var manifestKinds = VectorManifest.Kinds();

    var dispatched = FieldKindDispatch.Kinds;

    dispatched.ShouldBe(manifestKinds);
  }

  [Fact]
  public void Manifest_WithEveryKind_HasThreeValidAndThreeInvalidVectors()
  {
    var kinds = VectorManifest.Kinds();

    var underCovered = kinds.Where(kind => VectorManifest.Vectors(kind, Valid).Length < MinimumVectors
      || VectorManifest.Vectors(kind, Invalid).Length < MinimumVectors).ToList();

    underCovered.ShouldBeEmpty();
  }
}
