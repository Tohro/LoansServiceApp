using Contract.Models;

namespace Loan.Domain.Models
{
    public class Loan
    {
        /// <summary>
        /// Статус заявки: опубликована или снята с публикации
        /// </summary>
        public LoanStatus Status { get; set; }

        /// <summary>
        /// Уникальный номер заявки (используется как идентификатор)
        /// </summary>
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// Сумма займа
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Срок займа в днях или месяцах
        /// </summary>
        public int TermValue { get; set; }

        /// <summary>
        /// Процентная ставка по займу
        /// </summary>
        public decimal InterestValue { get; set; }

        /// <summary>
        /// Дата и время создания заявки
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Дата и время последнего обновления заявки
        /// </summary>
        public DateTimeOffset ModifiedAt { get; set; }
    }
}