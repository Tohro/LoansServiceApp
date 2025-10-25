namespace Loan.Domain.UseCases.LoanOperations.ChangeLoan;

public interface IUpdateLoanStorage : IStorage
{
    Task<Models.Loan?> UpdateLoanAsync(string number,CancellationToken token);
}