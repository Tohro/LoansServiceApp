using MediatR;
using Microsoft.Extensions.Logging;

namespace Loan.Domain.UseCases.LoanOperations.GetLoans;

internal class GetAllLoansUseCase(
    ILogger<GetAllLoansUseCase> logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetAllLoansQuery,Result<IEnumerable<Models.Loan>>>
{
    public async Task<Result<IEnumerable<Models.Loan>>> Handle(GetAllLoansQuery request, CancellationToken cancellationToken)
    {
        await using var scope = await unitOfWork.StartScope(cancellationToken);
        
        var allLoansStorage = scope.GetStorage<IGetAllLoansStorage>();
        
        var allLoans = await allLoansStorage.GetAllLoansAsync(cancellationToken);

        await scope.Commit(cancellationToken);
        
        return Result<IEnumerable<Models.Loan>>.Ok(allLoans);
    }
}