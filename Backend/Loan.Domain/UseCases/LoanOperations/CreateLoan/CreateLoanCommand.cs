using Contract.Models;
using Loan.Domain.Models;
using MediatR;

namespace Loan.Domain.UseCases.LoanOperations.CreateLoan;


public record CreateLoanCommand(
     decimal Amount,
     int TermValue,
     decimal InterestValue
) : IRequest<Result<Models.Loan>>;
