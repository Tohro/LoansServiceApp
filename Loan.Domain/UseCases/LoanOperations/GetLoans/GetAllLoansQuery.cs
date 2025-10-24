using MediatR;

namespace Loan.Domain.UseCases.LoanOperations.GetLoans;

public record GetAllLoansQuery():IRequest<Result<IEnumerable<Models.Loan>>>;