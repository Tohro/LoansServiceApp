using Contract.Models;

namespace Loan.WebApi.Models;

public record FilterLoans(
    LoanStatus? Status,
    decimal? MinAmount,
    decimal? MaxAmount,
    int? MinTerm,
    int? MaxTerm
);