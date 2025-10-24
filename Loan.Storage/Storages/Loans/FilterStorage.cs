using Contract.Models;
using Loan.Domain.UseCases.LoanOperations.FiltersQuery;
using Microsoft.EntityFrameworkCore;

namespace Loan.Storage.Storages.Loans;

internal class FilterStorage(DbLoanContext context) : IFilterStorage
{
    public async Task<IEnumerable<Domain.Models.Loan>> GetAllFilteredLoans(
        LoanStatus? status,
        decimal? minAmount,
        decimal? maxAmount,
        int? minTerm,
        int? maxTerm,
        CancellationToken cancellationToken)
    {
        var query = context.Loans.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(l => l.Status == status.Value);
        }

        if (minAmount.HasValue)
        {
            query = query.Where(l => l.Amount >= minAmount.Value);
        }

        if (maxAmount.HasValue)
        {
            query = query.Where(l => l.Amount <= maxAmount.Value);
        }

        if (minTerm.HasValue)
        {
            query = query.Where(l => l.TermValue >= minTerm.Value);
        }

        if (maxTerm.HasValue)
        {
            query = query.Where(l => l.TermValue <= maxTerm.Value);
        }

        var filteredData = await query
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        
        return filteredData.Select(data =>
        {
            return new Domain.Models.Loan()
            {
                Status = data.Status,
                Number = data.Number,
                Amount = data.Amount,
                TermValue = data.TermValue,
                InterestValue = data.InterestValue,
                CreatedAt = data.CreatedAt,
                ModifiedAt = data.ModifiedAt
            };
        });
        
    }

}