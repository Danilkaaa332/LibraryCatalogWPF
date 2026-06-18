using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using LibraryCatalogWPF.Models;

namespace LibraryCatalogWPF.DataAccess
{
    /// <summary>
    /// Репозиторий для работы с данными библиотеки.
    /// Содержит методы для поиска, выдачи, возврата книг и работы со штрафами.
    /// </summary>
    public class LibraryRepository
    {
        /// <summary>
        /// Получает список всех книг с информацией об авторе.
        /// </summary>
        /// <returns>Список книг с заполненным свойством Author.</returns>
        public List<Book> GetAllBooks()
        {
            using (var context = new LibraryContext())
            {
                return context.Books.Include(b => b.Author).ToList();
            }
        }

        /// <summary>
        /// Выполняет поиск книг по названию или имени автора.
        /// Если строка поиска пустая, возвращает все книги.
        /// </summary>
        /// <param name="searchText">Текст для поиска (часть названия или имени автора).</param>
        /// <returns>Список книг, удовлетворяющих условию поиска.</returns>
        public List<Book> SearchBooks(string searchText)
        {
            using (var context = new LibraryContext())
            {
                if (string.IsNullOrWhiteSpace(searchText))
                    return GetAllBooks();

                return context.Books.Include(b => b.Author).Where(b => b.Title.Contains(searchText) || b.Author.Name.Contains(searchText)).ToList();
            }
        }

        /// <summary>
        /// Выдаёт книгу читателю на указанный срок. Уменьшает количество доступных копий.
        /// Создаёт запись о выдаче в таблице Loans.
        /// </summary>
        /// <param name="bookId">ID книги.</param>
        /// <param name="readerId">ID читателя.</param>
        /// <param name="loanPeriodDays">Срок выдачи в днях (по умолчанию 14).</param>
        /// <returns>True, если выдача успешна.</returns>
        /// <exception cref="Exception">Выбрасывается, если книга или читатель не найдены, 
        /// либо нет доступных копий.</exception>
        public bool LoanBook(int bookId, int readerId, int loanPeriodDays = 14)
        {
            using (var context = new LibraryContext())
            {
                var book = context.Books.Find(bookId);
                var reader = context.Readers.Find(readerId);

                if (book == null || reader == null)
                    throw new Exception("Книга или читатель не найдены.");
                if (book.TotalCopies <= 0)
                    throw new Exception("Нет доступных копий книги.");

                book.TotalCopies--;

                var todayDate = DateTime.Now.Date;

                var loan = new Loan
                {
                    BookId = bookId,
                    ReaderId = readerId,
                    LoanDate = todayDate,
                    ReturnDate = todayDate.AddDays(loanPeriodDays),
                    ActualReturnDate = null
                };

                context.Loans.Add(loan);

                context.LoanHistories.Add(new LoanHistory
                {
                    ReaderId = readerId,
                    BookId = bookId,
                    LoanDate = todayDate
                });

                context.SaveChanges();
                return true;
            }
        }

        /// <summary>
        /// Возвращает книгу в библиотеку. Рассчитывает и начисляет штраф при просрочке.
        /// Штраф начисляется из расчёта 10 руб. за каждый день просрочки.
        /// </summary>
        /// <param name="loanId">ID записи о выдаче.</param>
        /// <exception cref="Exception">Выбрасывается, если запись о выдаче не найдена
        /// или книга уже была возвращена.</exception>
        public void ReturnBook(int loanId)
        {
            using (var context = new LibraryContext())
            {
                var loan = context.Loans.Include(l => l.Book).FirstOrDefault(l => l.Id == loanId);

                if (loan == null)
                    throw new Exception("Запись о выдаче не найдена.");
                if (loan.ActualReturnDate != null)
                    throw new Exception("Эта книга уже была возвращена.");

                loan.Book.TotalCopies++;

                var todayDate = DateTime.Now.Date;
                loan.ActualReturnDate = todayDate;

                if (todayDate > loan.ReturnDate)
                {
                    var overdueDays = (todayDate - loan.ReturnDate).Days;
                    var fineAmount = overdueDays * 10.00m;

                    var fine = new Fine
                    {
                        LoanId = loan.Id,
                        Amount = fineAmount,
                        IsPaid = false
                    };
                    context.Fines.Add(fine);
                }

                context.SaveChanges();
            }
        }

        /// <summary>
        /// Оплачивает все неоплаченные штрафы читателя.
        /// После оплаты читатель может снова брать книги.
        /// </summary>
        /// <param name="readerId">ID читателя.</param>
        /// <exception cref="Exception">Выбрасывается, если читатель не найден
        /// или у него нет неоплаченных штрафов.</exception>
        public void PayAllFines(int readerId)
        {
            using (var context = new LibraryContext())
            {
                var reader = context.Readers.Find(readerId);
                if (reader == null)
                    throw new Exception("Читатель не найден.");

                var unpaidFines = context.Fines.Where(f => !f.IsPaid && f.Loan.ReaderId == readerId).ToList();

                if (!unpaidFines.Any())
                    throw new Exception("У читателя нет неоплаченных штрафов.");

                foreach (var fine in unpaidFines)
                {
                    fine.IsPaid = true;
                }

                context.SaveChanges();
            }
        }

        /// <summary>
        /// Получает список должников — читателей с просроченными книгами
        /// или неоплаченными штрафами.
        /// </summary>
        /// <returns>Список читателей-должников.</returns>
        public List<Reader> GetDebtors()
        {
            using (var context = new LibraryContext())
            {
                var todayDate = DateTime.Now.Date;
                var debtorIdsFromLoans = context.Loans.Where(l => l.ActualReturnDate == null && l.ReturnDate < todayDate).Select(l => l.ReaderId);
                var debtorIdsFromFines = context.Fines.Where(f => !f.IsPaid).Select(f => f.Loan.ReaderId);
                var allDebtorIds = debtorIdsFromLoans.Union(debtorIdsFromFines).Distinct().ToList();

                return context.Readers.Where(r => allDebtorIds.Contains(r.Id)).ToList();
            }
        }
    }
}