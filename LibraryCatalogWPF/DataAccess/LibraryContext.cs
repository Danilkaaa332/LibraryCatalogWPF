using System.Data.Entity;
using LibraryCatalogWPF.Models;

namespace LibraryCatalogWPF.DataAccess
{
    /// <summary>
    /// Контекст базы данных библиотеки. Обеспечивает подключение к MS SQL Server
    /// и доступ к таблицам через Entity Framework 6.
    /// </summary>
    public class LibraryContext : DbContext
    {
        /// <summary>
        /// Инициализирует контекст с явным указанием строки подключения.
        /// </summary>
        public LibraryContext() : base("Server=localhost;Database=LibraryCatalog;Integrated Security=True;") { }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<LoanHistory> LoanHistories { get; set; }
    }
}