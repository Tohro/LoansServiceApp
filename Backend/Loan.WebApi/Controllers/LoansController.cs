using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;
using Loan.Domain.UseCases.LoanOperations.FiltersQuery;
using Loan.Domain.UseCases.LoanOperations.GetLoans;
using Loan.WebApi.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Loan.WebApi.Controllers;

/// <summary>
/// Контроллер для управления заявками на займ
/// </summary>
[ApiController]
[Route("api")]
public class LoansController(ILogger<LoansController> _logger,IMediator mediator):ControllerBase
{
    /// <summary>
    /// Получение списка всех заявок
    /// </summary>
    /// <param name="token">Токен отмены операции</param>
    /// <returns>Список всех заявок</returns>
    /// <response code="200">Успешное получение списка заявок</response>
    [HttpGet("get")]
    [ProducesResponseType(typeof(IEnumerable<Models.Loan>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLoans(
        CancellationToken token)
    {
        var response = await mediator.Send(new GetAllLoansQuery(), token); 
        return TransformData(response);
    }
    
    /// <summary>
    /// Создание новой заявки на займ
    /// </summary>
    /// <param name="request">Данные для создания заявки (сумма, срок, процентная ставка)</param>
    /// <param name="token">Токен отмены операции</param>
    /// <returns>Созданная заявка со статусом Published</returns>
    /// <response code="200">Заявка успешно создана</response>
    /// <response code="400">Ошибка валидации (Amount, TermValue, InterestValue должны быть > 0)</response>
    [HttpPost("loans")]
    [ProducesResponseType(typeof(Models.Loan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateLoan(
        [FromBody] CreateLoan request,
        CancellationToken token)
    {
        var response = await mediator.Send(new CreateLoanCommand(request.Amount,request.TermValue,request.InterestValue), token); 
        return TransformData(response);
    }
    
    /// <summary>
    /// Изменение статуса заявки (Published ↔ Unpublished)
    /// </summary>
    /// <param name="request">Номер заявки для изменения статуса</param>
    /// <param name="token">Токен отмены операции</param>
    /// <returns>Обновленная заявка с новым статусом и ModifiedAt</returns>
    /// <response code="200">Статус заявки успешно изменен</response>
    /// <response code="404">Заявка с указанным номером не найдена</response>
    [HttpPost("change")]
    [ProducesResponseType(typeof(Models.Loan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeLoan(
        [FromBody] ChangeLoan request,
        CancellationToken token)
    {
        var response = await mediator.Send(new UpdateLoanCommand(request.Number), token); 
        return TransformData(response);
    }
    
    /// <summary>
    /// Фильтрация заявок по заданным параметрам
    /// </summary>
    /// <param name="request">Параметры фильтрации (статус, диапазон суммы, диапазон срока)</param>
    /// <param name="token">Токен отмены операции</param>
    /// <returns>Отфильтрованный список заявок</returns>
    /// <response code="200">Успешное получение отфильтрованного списка</response>
    [HttpPost("filter")]
    [ProducesResponseType(typeof(IEnumerable<Models.Loan>), StatusCodes.Status200OK)]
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