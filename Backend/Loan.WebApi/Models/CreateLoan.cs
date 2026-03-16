namespace Loan.WebApi.Models;

/// <summary>
/// Модель для создания новой заявки на займ
/// </summary>
/// <param name="Amount">Сумма займа (должна быть > 0)</param>
/// <param name="TermValue">Срок займа в днях или месяцах (должен быть > 0)</param>
/// <param name="InterestValue">Процентная ставка по займу (должна быть > 0)</param>
public record CreateLoan(
    decimal Amount,
    int TermValue,
    decimal InterestValue);