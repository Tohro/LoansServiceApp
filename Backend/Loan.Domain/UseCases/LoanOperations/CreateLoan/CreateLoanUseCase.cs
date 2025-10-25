using Contract.Models;
using Loan.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;
namespace Loan.Domain.UseCases.LoanOperations.CreateLoan;

internal class CreateLoanUseCase(
    ILogger<CreateLoanUseCase> logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateLoanCommand,Result<Models.Loan>>
{
    public async Task<Result<Models.Loan>> Handle(CreateLoanCommand request, CancellationToken cancellationToken)
    {
        await using var scope = await unitOfWork.StartScope(cancellationToken);
        
        var loanStorage = scope.GetStorage<ICreateLoanStorage>();
        
        var loanCreated = await loanStorage.CreateLoanAsync(
            request.Amount,request.TermValue,
            request.InterestValue,
            cancellationToken);

        await scope.Commit(cancellationToken);
        
        return Result<Models.Loan>.Ok(loanCreated);
    }
}