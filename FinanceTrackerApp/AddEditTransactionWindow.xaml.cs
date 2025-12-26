using System;
using System.Windows;
namespace FinanceTrackerApp
{
    public partial class AddEditTransactionWindow : Window
    {
        public AddEditTransactionWindow()
        {
            InitializeComponent();
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            MainWindow.app.Transactions.Add(new Transaction
            {
                Id = 10,
                Date = Convert.ToString(date.Text),
                Description = Convert.ToString(description.Text),
                Sum = Convert.ToInt32(sum.Text),
                Category = Convert.ToString(category.Text)
            });
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
