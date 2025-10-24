using Contract.Models;
using Loan.Domain.Models;

namespace Loan.Domain.UseCases.LoanOperations.CreateLoan;

public interface ICreateLoanStorage: IStorage
{
    Task<Models.Loan> CreateLoanAsync(
        decimal amount,
        int termValue,
        decimal interestValue,
        CancellationToken token
        );

}