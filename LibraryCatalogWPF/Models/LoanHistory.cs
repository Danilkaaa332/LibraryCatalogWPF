using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryCatalogWPF.Models
{
    /// <summary>
    /// Модель истории выдач книг.
    /// Используется для хранения информации о том,
    /// какие книги и когда брали читатели.
    /// Применяется для построения рекомендаций.
    /// </summary>
    [Table("LoanHistory")]
    public class LoanHistory
    {
        /// <summary>
        /// Уникальный идентификатор записи истории.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор читателя.
        /// </summary>
        public int ReaderId { get; set; }

        /// <summary>
        /// Идентификатор книги.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Дата выдачи книги читателю.
        /// </summary>
        [Column(TypeName = "date")]
        public DateTime LoanDate { get; set; }

        /// <summary>
        /// Навигационное свойство — читатель,
        /// взявший книгу.
        /// </summary>
        public virtual Reader Reader { get; set; }

        /// <summary>
        /// Навигационное свойство — книга,
        /// которая была выдана.
        /// </summary>
        public virtual Book Book { get; set; }
    }
}