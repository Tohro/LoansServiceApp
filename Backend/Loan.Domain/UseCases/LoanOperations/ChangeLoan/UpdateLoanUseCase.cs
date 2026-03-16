using Loan.Domain.DomainExceptions;
using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Loan.Domain.UseCases.LoanOperations.ChangeLoan;

internal class UpdateLoanUseCase(
    ILogger<UpdateLoanUseCase> logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateLoanCommand,Result<Models.Loan>>
{
    public async Task<Result<Models.Loan>> Handle(UpdateLoanCommand request, CancellationToken cancellationToken)
    {
        await using var scope = await unitOfWork.StartScope(cancellationToken);
        
        var loanUpdateStorage = scope.GetStorage<IUpdateLoanStorage>();
        
        var loanUpdated = await loanUpdateStorage.UpdateLoanAsync(request.Number,cancellationToken);
        
        if (loanUpdated == null)
        {
            return Result<Models.Loan>.Fail(new NotFoundLoanDomainException($"Loan with id {request.Number} was not found"));
        }
        await scope.Commit(cancellationToken);
        
        return Result<Models.Loan>.Ok(loanUpdated);
    }
}