using Contract.Models;

namespace LoanWebApi.Models;

public record FilterLoans(
    LoanStatus? Status,
    decimal? MinAmount,
    decimal? MaxAmount,
    int? MinTerm,
    int? MaxTerm
);