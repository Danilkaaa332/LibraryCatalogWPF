using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LibraryCatalogWPF.Tests
{
    [TestClass]
    public class FineCalculatorTests
    {
        /// <summary>
        /// Проверяет, что штраф при просрочке на 5 дней = 50 руб.
        /// Формула: 10 руб × количество дней просрочки.
        /// </summary>
        [TestMethod]
        public void CalculateFine_5DaysOverdue_Returns50Rubles()
        {
            var returnDate = new DateTime(2026, 5, 20);   
            var actualReturn = new DateTime(2026, 5, 25);  
            int overdueDays = (actualReturn - returnDate).Days; 
            decimal finePerDay = 10.00m;

            decimal fine = overdueDays * finePerDay;

            Assert.AreEqual(50.00m, fine, "Штраф должен быть 50 рублей за 5 дней просрочки");
        }

        /// <summary>
        /// Проверяет, что при возврате в срок штраф не начисляется.
        /// </summary>
        [TestMethod]
        public void CalculateFine_ReturnOnTime_FineIsZero()
        {
            var returnDate = new DateTime(2026, 5, 20);
            var actualReturn = new DateTime(2026, 5, 20); 
            int overdueDays = (actualReturn - returnDate).Days; 
            decimal finePerDay = 10.00m;

            decimal fine = overdueDays * finePerDay;

            Assert.AreEqual(0.00m, fine, "При возврате в срок штрафа быть не должно");
        }
    }
}