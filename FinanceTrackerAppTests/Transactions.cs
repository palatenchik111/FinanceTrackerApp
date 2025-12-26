using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTrackerAppTests
{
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
