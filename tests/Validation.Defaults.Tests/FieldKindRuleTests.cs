using FluentValidation;
using Shouldly;
using Validation.Defaults.Constants;
using Validation.Defaults.Rules;

namespace Validation.Defaults.Tests;

public class FieldKindRuleTests
{
  private sealed record Account(string? Username, string? Password);

  private sealed class AccountValidator : AbstractValidator<Account>
  {
    public AccountValidator()
    {
      RuleFor(x => x.Username).ValidUsername();
      RuleFor(x => x.Password).ValidPassword();
    }
  }

  private readonly AccountValidator _validator = new();

  [Fact]
  public void ValidPassword_WithNoUppercase_ReturnsPasswordNeedsUpper()
  {
    var account = new Account("alice", "abcdefg1!");

    var result = _validator.Validate(account);

    result.Errors.Select(error => error.ErrorCode).ShouldBe(["PASSWORD_NEEDS_UPPER"]);
  }

  [Fact]
  public void ValidUsername_WithSpaceAndBang_ReturnsCharsetCodeAndMessage()
  {
    var account = new Account("bad name!", "Abcdefg1");

    var result = _validator.Validate(account);

    var error = result.Errors.ShouldHaveSingleItem();
    error.ErrorCode.ShouldBe("USERNAME_CHARSET");
    error.ErrorMessage.ShouldBe("Username may only contain letters, digits, underscore, dot, or dash.");
  }

  [Fact]
  public void ValidUsername_WithEmptyValue_ReturnsNoErrors()
  {
    var account = new Account(string.Empty, null);

    var result = _validator.Validate(account);

    result.IsValid.ShouldBeTrue();
  }

  [Theory]
  [InlineData("NotEmptyValidator", "REQUIRED")]
  [InlineData("NotNullValidator", "REQUIRED")]
  [InlineData("MaximumLengthValidator", "TOO_LONG")]
  [InlineData("MinimumLengthValidator", "TOO_SHORT")]
  [InlineData("RegularExpressionValidator", "INVALID_FORMAT")]
  [InlineData("PredicateValidator", "INVALID_FORMAT")]
  public void FromFluentValidation_WithBuiltInCode_ReturnsSharedCode(string builtIn, string shared)
  {
    var code = ValidationCodes.FromFluentValidation(builtIn);

    code.ShouldBe(shared);
  }

  [Theory]
  [InlineData("USERNAME_CHARSET")]
  [InlineData("RESERVED_PREFIX")]
  [InlineData("GreaterThanValidator")]
  public void FromFluentValidation_WithOtherCode_ReturnsItUnchanged(string other)
  {
    var code = ValidationCodes.FromFluentValidation(other);

    code.ShouldBe(other);
  }
}
