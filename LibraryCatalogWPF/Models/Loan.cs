using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryCatalogWPF.Models
{
    /// <summary>
    /// Модель выдачи книги читателю. Содержит даты выдачи, планового и фактического возврата.
    /// </summary>
    public class Loan
    {
        /// <summary>
        /// Уникальный идентификатор записи о выдаче (первичный ключ).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Внешний ключ на таблицу Books.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Внешний ключ на таблицу Readers.
        /// </summary>
        public int ReaderId { get; set; }

        /// <summary>
        /// Дата выдачи книги (тип DATE в БД).
        /// </summary>
        [Column(TypeName = "date")]
        public DateTime LoanDate { get; set; }

        /// <summary>
        /// Плановая дата возврата книги (тип DATE в БД).
        /// </summary>
        [Column(TypeName = "date")]
        public DateTime ReturnDate { get; set; }

        /// <summary>
        /// Фактическая дата возврата книги. NULL, если книга ещё не возвращена (тип DATE в БД).
        /// </summary>
        [Column(TypeName = "date")]
        public DateTime? ActualReturnDate { get; set; }

        /// <summary>
        /// Навигационное свойство — книга, которая была выдана.
        /// </summary>
        public virtual Book Book { get; set; }

        /// <summary>
        /// Навигационное свойство — читатель, взявший книгу.
        /// </summary>
        public virtual Reader Reader { get; set; }

        /// <summary>
        /// Навигационное свойство — штрафы, связанные с этой выдачей.
        /// </summary>
        public virtual ICollection<Fine> Fines { get; set; }
    }
}