using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using LibraryCatalogWPF.DataAccess;

namespace LibraryCatalogWPF.Tests
{
    [TestClass]
    public class LibraryRepositoryIntegrationTests
    {
        [TestMethod]
        public void LoanBook_BookDoesNotExist_ThrowsException()
        {
            var repository = new LibraryRepository();

            int nonExistingBookId = -1;
            int existingReaderId = 1;

            try
            {
                repository.LoanBook(nonExistingBookId, existingReaderId);

                Assert.Fail("Ожидалось исключение.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Книга или читатель не найдены.",ex.Message);
            }
        }
    }
}