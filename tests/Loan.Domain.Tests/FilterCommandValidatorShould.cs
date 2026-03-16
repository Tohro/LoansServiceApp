using Contract.Models;
using FluentValidation.TestHelper;
using Loan.Domain.UseCases.LoanOperations.FiltersQuery;

namespace Loan.Domain.Tests;

public class FilterCommandValidatorShould
{
    private readonly FilterCommandValidator _validator;

    public FilterCommandValidatorShould()
    {
        _validator = new FilterCommandValidator();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetValidCommands))]
    public async Task PassValidation_WhenCommandIsValid(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidMinAmountCommands))]
    public async Task FailValidation_WhenMinAmountIsNegative(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.MinAmount)
            .WithErrorMessage("Минимальная сумма не может быть отрицательной.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidMaxAmountCommands))]
    public async Task FailValidation_WhenMaxAmountIsNegative(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.MaxAmount)
            .WithErrorMessage("Максимальная сумма не может быть отрицательной.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidAmountRangeCommands))]
    public async Task FailValidation_WhenMinAmountGreaterThanMaxAmount(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor("MixMaxAmount")
            .WithErrorMessage("Минимальная сумма не может превышать максимальную.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidMinTermCommands))]
    public async Task FailValidation_WhenMinTermIsNegative(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.MinTerm)
            .WithErrorMessage("Минимальный срок не может быть отрицательным.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidMaxTermCommands))]
    public async Task FailValidation_WhenMaxTermIsNegative(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.MaxTerm)
            .WithErrorMessage("Максимальный срок не может быть отрицательным.");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "Validator")]
    [MemberData(nameof(GetInvalidTermRangeCommands))]
    public async Task FailValidation_WhenMinTermGreaterThanMaxTerm(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        // Act
        var result = await _validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor("MixMaxTerm")
            .WithErrorMessage("Минимальный срок не может превышать максимальный.");
    }

    public static IEnumerable<object?[]> GetValidCommands()
    {
        // Все параметры null
        yield return new object?[] { null, null, null, null, null };
        
        // Только статус
        yield return new object?[] { LoanStatus.Published, null, null, null, null };
        yield return new object?[] { LoanStatus.Unpublished, null, null, null, null };
        
        // Валидные диапазоны сумм
        yield return new object?[] { null, 0m, 10000m, null, null };
        yield return new object?[] { null, 5000m, 50000m, null, null };
        yield return new object?[] { null, 10000m, 10000m, null, null }; // Min = Max
        
        // Валидные диапазоны сроков
        yield return new object?[] { null, null, null, 0, 12 };
        yield return new object?[] { null, null, null, 6, 24 };
        yield return new object?[] { null, null, null, 12, 12 }; // Min = Max
        
        // Только минимальные значения
        yield return new object?[] { null, 1000m, null, null, null };
        yield return new object?[] { null, null, null, 6, null };
        
        // Только максимальные значения
        yield return new object?[] { null, null, 50000m, null, null };
        yield return new object?[] { null, null, null, null, 36 };
        
        // Все параметры заполнены
        yield return new object?[] { LoanStatus.Published, 5000m, 50000m, 6, 36 };
    }

    public static IEnumerable<object?[]> GetInvalidMinAmountCommands()
    {
        yield return new object?[] { null, -1m, null, null, null };
        yield return new object?[] { null, -1000m, 10000m, null, null };
        yield return new object?[] { null, -0.01m, null, null, null };
    }

    public static IEnumerable<object?[]> GetInvalidMaxAmountCommands()
    {
        yield return new object?[] { null, null, -1m, null, null };
        yield return new object?[] { null, 1000m, -10000m, null, null };
        yield return new object?[] { null, null, -0.01m, null, null };
    }

    public static IEnumerable<object?[]> GetInvalidAmountRangeCommands()
    {
        yield return new object?[] { null, 10000m, 5000m, null, null };
        yield return new object?[] { null, 50000m, 10000m, null, null };
        yield return new object?[] { null, 100m, 99.99m, null, null };
    }

    public static IEnumerable<object?[]> GetInvalidMinTermCommands()
    {
        yield return new object?[] { null, null, null, -1, null };
        yield return new object?[] { null, null, null, -12, 24 };
        yield return new object?[] { null, null, null, -100, null };
    }

    public static IEnumerable<object?[]> GetInvalidMaxTermCommands()
    {
        yield return new object?[] { null, null, null, null, -1 };
        yield return new object?[] { null, null, null, 12, -24 };
        yield return new object?[] { null, null, null, null, -100 };
    }

    public static IEnumerable<object?[]> GetInvalidTermRangeCommands()
    {
        yield return new object?[] { null, null, null, 24, 12 };
        yield return new object?[] { null, null, null, 36, 6 };
        yield return new object?[] { null, null, null, 10, 9 };
    }
}
