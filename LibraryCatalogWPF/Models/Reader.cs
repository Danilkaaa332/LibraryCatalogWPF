using System.Collections.Generic;

namespace LibraryCatalogWPF.Models
{
    /// <summary>
    /// Модель читателя библиотеки. Содержит ФИО и контактный телефон.
    /// </summary>
    public class Reader
    {
        /// <summary>
        /// Уникальный идентификатор читателя (первичный ключ).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Полное имя читателя.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Контактный телефон читателя.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Навигационное свойство — список выдач этого читателя.
        /// </summary>
        public virtual ICollection<Loan> Loans { get; set; }
    }
}