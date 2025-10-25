using MediatR;

namespace Loan.Domain.UseCases.LoanOperations.ChangeLoan;

public record UpdateLoanCommand(string Number):IRequest<Result<Models.Loan>>;