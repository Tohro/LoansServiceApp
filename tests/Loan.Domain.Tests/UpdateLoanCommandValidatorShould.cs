using FluentValidation.TestHelper;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;

namespace Loan.Domain.Tests;

public class UpdateLoanCommandValidatorShould
{
    private readonly UpdateLoanCommandValidator _validator;

    public UpdateLoanCommandValidatorShould()
    {
        _validator = new UpdateLoanCommandValidator();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetValidCommands))]
    public async Task PassValidation_WhenCommandIsValid(string number)
    {
        // Arrange
        var command = new UpdateLoanCommand(number);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetEmptyNumberCommands))]
    public async Task FailValidation_WhenNumberIsEmpty(string number)
    {
        // Arrange
        var command = new UpdateLoanCommand(number);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Number)
            .WithErrorMessage("Номер заявки не должен быть пустым.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidGuidCommands))]
    public async Task FailValidation_WhenNumberIsNotValidGuid(string number)
    {
        // Arrange
        var command = new UpdateLoanCommand(number);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Number)
            .WithErrorMessage("Номер заявки должен быть корректным GUID.");
    }

    public static IEnumerable<object[]> GetValidCommands()
    {
        yield return new object[] { Guid.NewGuid().ToString() };
        yield return new object[] { "a1b2c3d4-e5f6-7890-abcd-ef1234567890" };
        yield return new object[] { "00000000-0000-0000-0000-000000000000" };
        yield return new object[] { Guid.NewGuid().ToString().ToUpper() };
    }

    public static IEnumerable<object[]> GetEmptyNumberCommands()
    {
        yield return new object[] { "" };
        yield return new object[] { string.Empty };
    }

    public static IEnumerable<object[]> GetInvalidGuidCommands()
    {
        yield return new object[] { "not-a-guid" };
        yield return new object[] { "12345" };
        yield return new object[] { "abc-def-ghi" };
        yield return new object[] { "LOAN-001" };
        yield return new object[] { "a1b2c3d4-e5f6-7890-abcd" }; // Неполный GUID
    }
}
