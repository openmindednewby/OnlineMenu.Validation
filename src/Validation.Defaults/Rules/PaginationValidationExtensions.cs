using FluentValidation;

namespace Validation.Defaults.Rules;

/// <summary>
/// Validation extensions for pagination parameters.
/// </summary>
public static class PaginationValidationExtensions
{
  /// <summary>
  /// Validates that a page number is >= 1.
  /// </summary>
  public static IRuleBuilderOptions<T, int> ValidPageNumber<T>(this IRuleBuilder<T, int> ruleBuilder)
  {
    return ruleBuilder
      .GreaterThanOrEqualTo(1)
      .WithMessage("{PropertyName} must be at least 1.");
  }

  /// <summary>
  /// Validates that a skip value is >= 0.
  /// </summary>
  public static IRuleBuilderOptions<T, int> ValidSkip<T>(this IRuleBuilder<T, int> ruleBuilder)
  {
    return ruleBuilder
      .GreaterThanOrEqualTo(0)
      .WithMessage("{PropertyName} must be at least 0.");
  }
}
