namespace Loan.Domain.UseCases.LoanOperations.GetLoans;

public interface IGetAllLoansStorage : IStorage
{
    Task<IEnumerable<Models.Loan>> GetAllLoansAsync(CancellationToken cancellationToken);
}