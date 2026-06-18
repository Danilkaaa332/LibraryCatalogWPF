using System.Collections.Generic;

namespace LibraryCatalogWPF.Models
{
    /// <summary>
    /// Модель автора книги. Содержит имя и список написанных книг.
    /// </summary>
    public class Author
    {
        /// <summary>
        /// Уникальный идентификатор автора (первичный ключ).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя автора.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Навигационное свойство — книги этого автора.
        /// </summary>
        public virtual ICollection<Book> Books { get; set; }
    }
}