using Contract.Models;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;
using Microsoft.EntityFrameworkCore;

namespace Loan.Storage.Storages.Loans;

internal class UpdateLoanStorage(DbLoanContext context): IUpdateLoanStorage
{
    public async Task<Domain.Models.Loan?> UpdateLoanAsync(string number,CancellationToken token)
    {
        var loan = await context.Loans
            .FirstOrDefaultAsync(l => l.Number == number,token);

        if (loan == null)
            return null;

        loan.Status = loan.Status == LoanStatus.Published
            ? LoanStatus.Unpublished
            : LoanStatus.Published;

        loan.ModifiedAt = DateTimeOffset.UtcNow;

        await context.SaveChangesAsync();

        var newLoanStatus = new Domain.Models.Loan()
        {
            Status = loan.Status,
            Number = loan.Number,
            Amount = loan.Amount,
            TermValue = loan.TermValue,
            InterestValue = loan.InterestValue,
            CreatedAt = loan.CreatedAt,
            ModifiedAt = loan.ModifiedAt
        };

        return newLoanStatus;

    }
}