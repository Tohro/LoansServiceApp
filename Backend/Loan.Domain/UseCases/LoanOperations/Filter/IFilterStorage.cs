using Contract.Models;

namespace Loan.Domain.UseCases.LoanOperations.FiltersQuery;

public interface IFilterStorage : IStorage
{
    Task<IEnumerable<Models.Loan>> GetAllFilteredLoans(
        LoanStatus? status,
        decimal? minAmount,
        decimal? maxAmount,
        int? minTerm,
        int? maxTerm,
        CancellationToken token
        );
}