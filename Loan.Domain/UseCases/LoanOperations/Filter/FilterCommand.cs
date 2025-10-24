using Contract.Models;
using MediatR;

namespace Loan.Domain.UseCases.LoanOperations.FiltersQuery;

public record FilterCommand(
    LoanStatus? Status,
    decimal? MinAmount,
    decimal? MaxAmount,
    int? MinTerm,
    int? MaxTerm
    ) : IRequest<Result<IEnumerable<Models.Loan>>>;