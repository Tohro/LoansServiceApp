using FluentValidation;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;

namespace Loan.Domain.UseCases.LoanOperations.CreateLoan;

internal class UpdateLoanCommandValidator: AbstractValidator<UpdateLoanCommand>
{
    public UpdateLoanCommandValidator()
    {
        RuleFor(l => l.Number)
            .NotEmpty()
            .WithMessage("Номер заявки не должен быть пустым.")
            .Must(v => Guid.TryParse(v, out _))
            .WithMessage("Номер заявки должен быть корректным GUID.");
    }

}