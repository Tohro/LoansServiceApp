using Contract.Models;
using Loan.Domain.Models;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;
using Microsoft.Extensions.Logging;

namespace Loan.Storage.Storages.Loans;

internal class CreateLoanStorage(
    DbLoanContext context,IGuidFactory guidFactory,
    ILogger<CreateLoanStorage> logger) : ICreateLoanStorage
{
    
    public async Task<Domain.Models.Loan> CreateLoanAsync(
        decimal amount, 
        int termValue,
        decimal interestValue,
        CancellationToken token)
    {
        var loan = new Entities.Loan
        {
            Status = LoanStatus.Published,
            Number = guidFactory.GetGuid().ToString(),
            Amount = amount,
            TermValue = termValue,
            InterestValue = interestValue,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };

        context.Loans.Add(loan);
        await context.SaveChangesAsync(token);

        Domain.Models.Loan loanNew = new ()
        {
            Status = LoanStatus.Published,
            Number = guidFactory.GetGuid().ToString(),
            Amount = amount,
            TermValue = termValue,
            InterestValue = interestValue,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };
        
        return loanNew;


    }
}