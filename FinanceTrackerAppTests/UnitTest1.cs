using Xunit;
using FluentAssertions;
using System.Transactions;
using Xunit;


namespace FinanceTrackerAppTests
{
    public class FinanceTrackerAppTests
    {
        public FinanceTrackerAppTests()
        {
            ResetTestData();
        }

        private void ResetTestData()
        {
            ApplicationViewModel.app = new ApplicationViewModel();
        }

        [Fact]
        public void DeleteTransactionTest()
        {
            var existing = ApplicationViewModel.app.Transactions[1];

            bool result = ApplicationViewModel.TryDeleteTransaction(existing);

            Assert.True(result);
            Assert.Equal(4, ApplicationViewModel.app.Transactions.Count);
            Assert.DoesNotContain(existing, ApplicationViewModel.app.Transactions);
        }

        [Fact]
        public void GetTotalSumTest()
        {
            int total = ApplicationViewModel.GetTotalSum();

            Assert.Equal(7050, total);
        }

        [Fact]
        public void GetTotalSumTestReturnZero()
        {
            ApplicationViewModel.app.Transactions.Clear();

            int total = ApplicationViewModel.GetTotalSum();

            Assert.Equal(0, total);
        }

        [Fact]
        public void TryDeleteTransactionTestTransactionTwice()
        {
            var tx = ApplicationViewModel.app.Transactions.First(t => t.Id == 3);

            bool firstDelete = ApplicationViewModel.TryDeleteTransaction(tx);
            bool secondDelete = ApplicationViewModel.TryDeleteTransaction(tx);

            Assert.True(firstDelete);
            Assert.False(secondDelete);
            Assert.Equal(4, ApplicationViewModel.app.Transactions.Count);
        }
    }
}