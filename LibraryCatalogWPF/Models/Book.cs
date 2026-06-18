using System.Collections.Generic;

namespace LibraryCatalogWPF.Models
{
    /// <summary>
    /// Модель книги. Содержит название, ISBN, количество копий и ссылку на автора.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Уникальный идентификатор книги (первичный ключ).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название книги.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Внешний ключ на таблицу Authors.
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Международный стандартный номер книги.
        /// </summary>
        public string ISBN { get; set; }

        /// <summary>
        /// Общее количество доступных копий книги.
        /// </summary>
        public int TotalCopies { get; set; }

        /// <summary>
        /// Навигационное свойство — автор книги.
        /// </summary>
        public virtual Author Author { get; set; }

        /// <summary>
        /// Навигационное свойство — список выдач этой книги.
        /// </summary>
        public virtual ICollection<Loan> Loans { get; set; }
    }
}