using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using LibraryCatalogWPF.DataAccess;
using LibraryCatalogWPF.Models;

namespace LibraryCatalogWPF.Services
{
    /// <summary>
    /// Сервис рекомендаций книг на основе истории выдач.
    /// Использует принцип collaborative filtering —
    /// рекомендует книги, которые часто брали вместе
    /// с выбранной книгой.
    /// </summary>
    public class RecommendationService
    {
        /// <summary>
        /// Получает список книг, которые чаще всего
        /// брали читатели вместе с указанной книгой.
        /// </summary>
        /// <param name="bookId">
        /// ID книги, для которой строятся рекомендации.
        /// </param>
        /// <param name="topN">
        /// Максимальное количество рекомендаций.
        /// По умолчанию 5.
        /// </param>
        /// <returns>
        /// Список рекомендуемых книг.
        /// </returns>
        public List<Book> GetTopSimilarBooks(int bookId,int topN = 5)
        {
            using (var context = new LibraryContext())
            {
                var readersWhoReadBook =context.LoanHistories.Where(l => l.BookId == bookId).Select(l => l.ReaderId).Distinct().ToList();

                if (!readersWhoReadBook.Any())
                    return new List<Book>();

                var recommendations = context.LoanHistories.Where(l =>readersWhoReadBook.Contains(l.ReaderId) && l.BookId != bookId).GroupBy(l => l.BookId).Select(g => new{BookId = g.Key,Score = g.Count()}).OrderByDescending(x => x.Score).Take(topN).ToList();
                var ids = recommendations.Select(x => x.BookId).ToList();

                return context.Books.Include(b => b.Author).Where(b => ids.Contains(b.Id)).ToList();
            }
        }

        /// <summary>
        /// Получает персональные рекомендации для читателя.
        /// Исключает книги, которые читатель уже брал ранее.
        /// </summary>
        /// <param name="readerId">
        /// ID читателя.
        /// </param>
        /// <param name="bookId">
        /// ID книги, относительно которой строятся рекомендации.
        /// </param>
        /// <param name="topN">
        /// Максимальное количество рекомендаций.
        /// По умолчанию 5.
        /// </param>
        /// <returns>
        /// Список рекомендуемых книг,
        /// которые читатель ещё не читал.
        /// </returns>
        public List<Book> GetTopSimilarBooksForReader(int readerId,int bookId,int topN = 5)
        {
            using (var context = new LibraryContext())
            {
                var alreadyRead = context.LoanHistories.Where(l => l.ReaderId == readerId).Select(l => l.BookId).Distinct().ToList();
                var readersWhoReadBook = context.LoanHistories.Where(l => l.BookId == bookId).Select(l => l.ReaderId).Distinct().ToList();
                var recommendedIds = context.LoanHistories.Where(l =>readersWhoReadBook.Contains(l.ReaderId) &&l.BookId != bookId &&!alreadyRead.Contains(l.BookId)).GroupBy(l => l.BookId).OrderByDescending(g => g.Count()).Take(topN).Select(g => g.Key).ToList();

                return context.Books.Include(b => b.Author).Where(b => recommendedIds.Contains(b.Id)).ToList();
            }
        }
    }
}