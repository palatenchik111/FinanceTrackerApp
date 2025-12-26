using System.Windows;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;

namespace FinanceTrackerApp
{
    public partial class MainWindow : Window
    {
        public static ApplicationViewModel app = new ApplicationViewModel();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ApplicationViewModel();
            transactionGrid.ItemsSource = app.Transactions;
        }

        private void AddTransaction(object sender, RoutedEventArgs e)
        {
            AddEditTransactionWindow window = new AddEditTransactionWindow();
            window.Show();
            transactionGrid.ItemsSource = app.Transactions.ToList();
        }

        private void DeleteTransaction(object sender, RoutedEventArgs e)
        {
            Transaction transaction = transactionGrid.SelectedItem as Transaction;

            if (transaction == null)
            {
                MessageBox.Show("Ничего не выбрано");
                return;
            }
            if (MessageBox.Show($"Вы хотите удалить эту запись?",
                "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = ApplicationViewModel.TryDeleteTransaction(transaction);
                    if (success)
                    {
                        MessageBox.Show("Запись удалена!");
                    }
                    else
                    {
                        MessageBox.Show("Ошибка: запись не найдена.");
                    }
                    transactionGrid.ItemsSource = app.Transactions.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void GetAllTransactions(object sender, RoutedEventArgs e)
        {
            int sum = ApplicationViewModel.GetTotalSum();
            MessageBox.Show($"Сумма = {sum}");
            transactionGrid.ItemsSource = app.Transactions.ToList();
        }
    }
    public class ApplicationViewModel : INotifyPropertyChanged
    {
        public static ApplicationViewModel app = new ApplicationViewModel();

        private Transaction selectedTransaction;

        public List<Transaction> Transactions { get; set; }

        public Transaction SelectedTransaction
        {
            get { return selectedTransaction; }
            set
            {
                selectedTransaction = value;
                OnPropertyChanged("SelectedTransaction");
            }
        }

        public ApplicationViewModel()
        {
            Transactions = new List<Transaction>
        {
            new Transaction {Id=1, Date="21.12.2025", Description="Зарплата", Sum=10000, Category="Работа" },
            new Transaction {Id=2, Date="21.12.2025", Description="Продукты", Sum=-1000, Category="Еда" },
            new Transaction {Id=3, Date="21.12.2025", Description="Транспорт", Sum=-100, Category="Транспорт" },
            new Transaction {Id=4, Date="23.12.2025", Description="Развлечения", Sum=-850, Category="Развлечения" },
            new Transaction {Id=5, Date="24.12.2025", Description="Продукты", Sum=-1000, Category="Еда" },
        };
        }

        public static bool TryDeleteTransaction(Transaction transaction)
        {
            if (transaction == null) return false;
            return app.Transactions.Remove(transaction);
        }

        public static int GetTotalSum()
        {
            return app.Transactions.Sum(t => t.Sum);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
    public class Transaction
    {
        public int id;
        public string date;
        public string description;
        public int sum;
        public string category;
        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged("Id");
            }
        }
        public string Date
        {
            get { return date; }
            set
            {
                date = value;
                OnPropertyChanged("Date");
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged("Description");
            }
        }
        public int Sum
        {
            get { return sum; }
            set
            {
                sum = value;
                OnPropertyChanged("Sum");
            }
        }
        public string Category
        {
            get { return category; }
            set
            {
                category = value;
                OnPropertyChanged("Category");
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}