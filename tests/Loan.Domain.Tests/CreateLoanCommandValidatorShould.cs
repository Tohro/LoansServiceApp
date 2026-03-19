using FluentValidation.TestHelper;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;

namespace Loan.Domain.Tests;

public class CreateLoanCommandValidatorShould
{
    private readonly CreateLoanCommandValidator _validator;

    public CreateLoanCommandValidatorShould()
    {
        _validator = new CreateLoanCommandValidator();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetValidCommands))]
    public async Task PassValidation_WhenCommandIsValid(decimal amount, int termValue, decimal interestValue)
    {
        // Arrange
        var command = new CreateLoanCommand(amount, termValue, interestValue);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidAmountCommands))]
    public async Task FailValidation_WhenAmountIsInvalid(decimal amount, int termValue, decimal interestValue)
    {
        // Arrange
        var command = new CreateLoanCommand(amount, termValue, interestValue);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Amount)
            .WithErrorMessage("Сумма займа должна быть больше 0.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidTermValueCommands))]
    public async Task FailValidation_WhenTermValueIsInvalid(decimal amount, int termValue, decimal interestValue)
    {
        // Arrange
        var command = new CreateLoanCommand(amount, termValue, interestValue);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.TermValue)
            .WithErrorMessage("Срок займа должен быть больше 0.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidInterestValueCommands))]
    public async Task FailValidation_WhenInterestValueIsInvalid(decimal amount, int termValue, decimal interestValue)
    {
        // Arrange
        var command = new CreateLoanCommand(amount, termValue, interestValue);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.InterestValue)
            .WithErrorMessage("Процентная ставка должна быть больше 0.");
    }

    public static IEnumerable<object[]> GetValidCommands()
    {
        yield return new object[] { 10000m, 12, 5.5m };
        yield return new object[] { 50000m, 24, 10.0m };
        yield return new object[] { 100000m, 36, 15.5m };
        yield return new object[] { 0.01m, 1, 0.01m };
    }

    public static IEnumerable<object[]> GetInvalidAmountCommands()
    {
        yield return new object[] { 0m, 12, 5.5m };
        yield return new object[] { -1000m, 24, 10.0m };
        yield return new object[] { -0.01m, 36, 15.5m };
    }

    public static IEnumerable<object[]> GetInvalidTermValueCommands()
    {
        yield return new object[] { 10000m, 0, 5.5m };
        yield return new object[] { 50000m, -12, 10.0m };
        yield return new object[] { 100000m, -1, 15.5m };
    }

    public static IEnumerable<object[]> GetInvalidInterestValueCommands()
    {
        yield return new object[] { 10000m, 12, 0m };
        yield return new object[] { 50000m, 24, -5.5m };
        yield return new object[] { 100000m, 36, -0.01m };
    }
}
