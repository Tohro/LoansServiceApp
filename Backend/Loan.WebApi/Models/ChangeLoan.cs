namespace Loan.WebApi.Models;

/// <summary>
/// Модель для изменения статуса заявки
/// </summary>
/// <param name="Number">Уникальный номер заявки для изменения статуса</param>
public record ChangeLoan(string Number);