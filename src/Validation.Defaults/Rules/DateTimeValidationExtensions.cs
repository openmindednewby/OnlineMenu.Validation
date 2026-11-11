using FluentValidation;

namespace Validation.Defaults.Rules;

public static class DateTimeValidationExtensions
{
  /// <summary>Validates that a <see cref="DateTimeOffset"/> is in UTC (offset zero).</summary>
  public static IRuleBuilderOptions<T, DateTimeOffset> MustBeUtc<T>(this IRuleBuilder<T, DateTimeOffset> ruleBuilder)
  {
    return ruleBuilder
      .Must(d => d.Offset == TimeSpan.Zero)
      .WithMessage("{PropertyName} must be UTC (Z).");
  }

  /// <summary>Validates that a nullable <see cref="DateTimeOffset"/>, when present, is in UTC (offset zero).</summary>
  public static IRuleBuilderOptions<T, DateTimeOffset?> MustBeUtc<T>(this IRuleBuilder<T, DateTimeOffset?> ruleBuilder)
  {
    return ruleBuilder
      .Must(d => !d.HasValue || d.Value.Offset == TimeSpan.Zero)
      .WithMessage("{PropertyName} must be UTC (Z).");
  }
}
