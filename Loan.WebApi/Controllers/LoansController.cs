using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;
using Loan.Domain.UseCases.LoanOperations.FiltersQuery;
using Loan.Domain.UseCases.LoanOperations.GetLoans;
using Loan.WebApi.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Loan.WebApi.Controllers;


[ApiController]
[Route("api")]
public class LoansController(ILogger<LoansController> _logger,IMediator mediator):ControllerBase
{
    //Получение всех заявок
    [HttpGet("get")]
    public async Task<IActionResult> GetLoans(
        CancellationToken token)
    {
        var response = await mediator.Send(new GetAllLoansQuery(), token); 
        return TransformData(response);
    }
    
    //Создание 
    [HttpPost("loans")]
    public async Task<IActionResult> CreateLoan(
        [FromBody] CreateLoan request,
        CancellationToken token)
    {
        var response = await mediator.Send(new CreateLoanCommand(request.Amount,request.TermValue,request.InterestValue), token); 
        return TransformData(response);
    }
    
    //Смена статуса
    [HttpPost("change")]
    public async Task<IActionResult> ChangeLoan(
        [FromBody] ChangeLoan request,
        CancellationToken token)
    {
        var response = await mediator.Send(new UpdateLoanCommand(request.Number), token); 
        return TransformData(response);
    }
    
    //Фильтрация
    [HttpPost("filter")]
    public async Task<IActionResult> FilterLoan(
        [FromBody] FilterLoans request,
        CancellationToken token)
    {
        
        var response = await mediator.Send(new FilterCommand(
                request.Status,
                request.MinAmount,
                request.MaxAmount,
                request.MinTerm,
                request.MaxTerm)
            , token); 
        
        return TransformData(response);
    }
    private static IActionResult TransformData(Result<Loan.Domain.Models.Loan> response)
    {
        Result<Models.Loan> resp;
        
        if (!response.Success)
            return new ObjectResult(response);
        
        resp = Result<Models.Loan>.Ok(new Models.Loan()
        {
            Status = response.Value.Status,
            Number = response.Value.Number,
            Amount = response.Value.Amount,
            TermValue = response.Value.TermValue,
            InterestValue = response.Value.InterestValue,
            CreatedAt = response.Value.CreatedAt,
            ModifiedAt = response.Value.ModifiedAt
        });
        
        return new ObjectResult(resp);
    }
    
    private static IActionResult TransformData(Result<IEnumerable<Loan.Domain.Models.Loan>> response)
    {
        Result<IEnumerable<Models.Loan>> resp;
        
        if (!response.Success)
            return new ObjectResult(response);
        
        resp = Result<IEnumerable<Models.Loan>>.Ok(
            response.Value.Select(
                data => new Models.Loan()
                {
                    Status = data.Status,
                    Number = data.Number,
                    Amount = data.Amount,
                    TermValue = data.TermValue,
                    InterestValue = data.InterestValue,
                    CreatedAt = data.CreatedAt,
                    ModifiedAt = data.ModifiedAt
                }
            ));
        
        return new ObjectResult(resp);
    }
}