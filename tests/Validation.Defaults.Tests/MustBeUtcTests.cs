using FluentValidation;
using Shouldly;
using Validation.Defaults.Rules;

namespace Validation.Defaults.Tests;

public class MustBeUtcTests
{
  private sealed record Window(DateTimeOffset StartsAt, DateTimeOffset? EndsAt);

  private sealed class WindowValidator : AbstractValidator<Window>
  {
    public WindowValidator()
    {
      RuleFor(x => x.StartsAt).MustBeUtc();
      RuleFor(x => x.EndsAt).MustBeUtc();
    }
  }

  private readonly WindowValidator _validator = new();

  [Fact]
  public void MustBeUtc_WithZeroOffset_IsValid()
  {
    var window = new Window(
      new DateTimeOffset(2026, 11, 11, 9, 30, 0, TimeSpan.Zero),
      new DateTimeOffset(2026, 11, 11, 10, 30, 0, TimeSpan.Zero));

    var result = _validator.Validate(window);

    result.IsValid.ShouldBeTrue();
  }

  [Fact]
  public void MustBeUtc_WithPlusTwoHourOffset_IsInvalid()
  {
    var window = new Window(
      new DateTimeOffset(2026, 11, 11, 9, 30, 0, TimeSpan.FromHours(2)),
      null);

    var result = _validator.Validate(window);

    result.IsValid.ShouldBeFalse();
    result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe("Starts At must be UTC (Z).");
  }

  [Fact]
  public void MustBeUtc_WithNullableAndPlusTwoHourOffset_IsInvalid()
  {
    var window = new Window(
      new DateTimeOffset(2026, 11, 11, 9, 30, 0, TimeSpan.Zero),
      new DateTimeOffset(2026, 11, 11, 10, 30, 0, TimeSpan.FromHours(2)));

    var result = _validator.Validate(window);

    result.IsValid.ShouldBeFalse();
    result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe("Ends At must be UTC (Z).");
  }

  [Fact]
  public void MustBeUtc_WithNullableNull_IsValid()
  {
    var window = new Window(new DateTimeOffset(2026, 11, 11, 9, 30, 0, TimeSpan.Zero), null);

    var result = _validator.Validate(window);

    result.IsValid.ShouldBeTrue();
  }
}
