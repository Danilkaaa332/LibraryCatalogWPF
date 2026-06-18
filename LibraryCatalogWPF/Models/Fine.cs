namespace LibraryCatalogWPF.Models
{
    /// <summary>
    /// Модель штрафа. Начисляется за просрочку возврата книги.
    /// </summary>
    public class Fine
    {
        /// <summary>
        /// Уникальный идентификатор штрафа (первичный ключ).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Внешний ключ на таблицу Loans — за какую выдачу начислен штраф.
        /// </summary>
        public int LoanId { get; set; }

        /// <summary>
        /// Сумма штрафа в рублях (10 руб. за день просрочки).
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Статус оплаты штрафа (true — оплачен, false — не оплачен).
        /// </summary>
        public bool IsPaid { get; set; }

        /// <summary>
        /// Навигационное свойство — запись о выдаче, за которую начислен штраф.
        /// </summary>
        public virtual Loan Loan { get; set; }
    }
}