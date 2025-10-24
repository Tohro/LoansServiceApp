using FluentValidation;

namespace Loan.Domain.UseCases.LoanOperations.CreateLoan;

internal class CreateLoanCommandValidator: AbstractValidator<CreateLoanCommand>
{
    public CreateLoanCommandValidator()
    {
        RuleFor(l => l.Amount)
            .GreaterThan(0)
            .WithMessage("Сумма займа должна быть больше 0.");

        RuleFor(l => l.TermValue)
            .GreaterThan(0)
            .WithMessage("Срок займа должен быть больше 0.");

        RuleFor(l => l.InterestValue)
            .GreaterThan(0)
            .WithMessage("Процентная ставка должна быть больше 0.");
    }

}