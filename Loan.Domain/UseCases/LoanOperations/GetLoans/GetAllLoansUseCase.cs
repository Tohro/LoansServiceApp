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
        
        logger.LogInformation("Начато выполнение запроса GetAllLoansQuery.");

        await using var scope = await unitOfWork.StartScope(cancellationToken);
        logger.LogDebug("Открыт UnitOfWork scope.");

        var allLoansStorage = scope.GetStorage<IGetAllLoansStorage>();
        logger.LogDebug("Получено хранилище IGetAllLoansStorage.");

        var allLoans = await allLoansStorage.GetAllLoansAsync(cancellationToken);
        logger.LogInformation("Получено {Count} заявок.", allLoans?.Count() ?? 0);

        await scope.Commit(cancellationToken);
        logger.LogDebug("Коммит транзакции завершён.");

        logger.LogInformation("Запрос GetAllLoansQuery успешно обработан.");
        return Result<IEnumerable<Models.Loan>>.Ok(allLoans);
    }
}