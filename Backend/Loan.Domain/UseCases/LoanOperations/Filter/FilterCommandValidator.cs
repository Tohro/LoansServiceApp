using FluentValidation;

namespace Loan.Domain.UseCases.LoanOperations.FiltersQuery;

public class FilterCommandValidator : AbstractValidator<FilterCommand>
{
    public FilterCommandValidator()
    {
        RuleFor(f => f.MinAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Минимальная сумма не может быть отрицательной.");

        RuleFor(f => f.MaxAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Максимальная сумма не может быть отрицательной.");

        RuleFor(f => f)
            .Must(f => !f.MinAmount.HasValue || !f.MaxAmount.HasValue || f.MinAmount <= f.MaxAmount)
            .WithMessage("Минимальная сумма не может превышать максимальную.")
            .WithName("MixMaxAmount");

        RuleFor(f => f.MinTerm)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Минимальный срок не может быть отрицательным.");

        RuleFor(f => f.MaxTerm)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Максимальный срок не может быть отрицательным.");

        RuleFor(f => f)
            .Must(f => !f.MinTerm.HasValue || !f.MaxTerm.HasValue || f.MinTerm <= f.MaxTerm)
            .WithMessage("Минимальный срок не может превышать максимальный.")
            .WithName("MixMaxTerm");
    }
}