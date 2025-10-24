using Loan.Domain.UseCases.LoanOperations.GetLoans;
using Microsoft.EntityFrameworkCore;

namespace Loan.Storage.Storages.Loans;

internal class GetAllLoansStorage(DbLoanContext context) : IGetAllLoansStorage
{
    public async Task<IEnumerable<Domain.Models.Loan>> GetAllLoansAsync(CancellationToken cancellationToken)
    {
        var allLoans = await context.Loans
            .AsNoTracking()
            .ToListAsync(cancellationToken);

       return allLoans.Select(data =>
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