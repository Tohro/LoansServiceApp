using Contract.Models;

namespace Loan.WebApi.Models;

/// <summary>
/// Модель для фильтрации заявок на займ
/// </summary>
/// <param name="Status">Фильтр по статусу заявки (Published или Unpublished)</param>
/// <param name="MinAmount">Минимальная сумма займа</param>
/// <param name="MaxAmount">Максимальная сумма займа</param>
/// <param name="MinTerm">Минимальный срок займа</param>
/// <param name="MaxTerm">Максимальный срок займа</param>
public record FilterLoans(
    LoanStatus? Status,
    decimal? MinAmount,
    decimal? MaxAmount,
    int? MinTerm,
    int? MaxTerm
);