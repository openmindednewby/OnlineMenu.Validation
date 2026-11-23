using FluentValidation;

namespace Validation.Defaults.Rules;

/// <summary>
/// Validation extensions for string fields.
/// </summary>
public static class StringValidationExtensions
{
  /// <summary>
  /// Validates that a string is an absolute HTTPS URL with a host. Rejects http:, javascript:,
  /// data:, relative and protocol-relative URLs, and any value containing whitespace.
  /// Null/empty values are allowed (use .NotEmpty() to require a value).
  /// </summary>
  public static IRuleBuilderOptions<T, string?> MustBeHttpsUrl<T>(this IRuleBuilder<T, string?> ruleBuilder)
  {
    return ruleBuilder
      .Must(value => string.IsNullOrEmpty(value) || IsHttpsUrl(value))
      .WithMessage("{PropertyName} must be an absolute HTTPS URL.");
  }

  private static bool IsHttpsUrl(string value)
  {
    if (value.Any(char.IsWhiteSpace) || value.Any(char.IsControl))
      return false;

    return Uri.TryCreate(value, UriKind.Absolute, out var uri)
      && uri.Scheme == Uri.UriSchemeHttps
      && !string.IsNullOrEmpty(uri.Host);
  }
}
