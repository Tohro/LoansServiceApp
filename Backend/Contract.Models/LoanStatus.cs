namespace Contract.Models;

/// <summary>
/// Статус займа
/// </summary>
public enum LoanStatus
{
    /// <summary>
    /// Займ опубликован и доступен для заявок
    /// </summary>
    Published,
    
    /// <summary>
    /// Займ снят с публикации
    /// </summary>
    Unpublished
}