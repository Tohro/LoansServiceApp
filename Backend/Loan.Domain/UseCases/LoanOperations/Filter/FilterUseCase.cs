using MediatR;
using Microsoft.Extensions.Logging;

namespace Loan.Domain.UseCases.LoanOperations.FiltersQuery;

public class FilterUseCase(
    ILogger<FilterUseCase> logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<FilterCommand,Result<IEnumerable<Models.Loan>>>
{
    public async Task<Result<IEnumerable<Models.Loan>>> Handle(FilterCommand request, CancellationToken cancellationToken)
    {
        await using var scope = await unitOfWork.StartScope(cancellationToken);
        
        var filterStorage = scope.GetStorage<IFilterStorage>();
        
        var filteredLoans = await filterStorage.GetAllFilteredLoans(
            request.Status,
            request.MinAmount,
            request.MaxAmount,
            request.MinTerm,
            request.MaxTerm,
            cancellationToken);

        await scope.Commit(cancellationToken);
        
        return Result<IEnumerable<Models.Loan>>.Ok(filteredLoans);
    }
}