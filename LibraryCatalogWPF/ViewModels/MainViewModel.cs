using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using LibraryCatalogWPF.DataAccess;
using LibraryCatalogWPF.Models;
using LibraryCatalogWPF.Services;

namespace LibraryCatalogWPF.ViewModels
{
    /// <summary>
    /// Основная ViewModel приложения.
    /// Обеспечивает взаимодействие между интерфейсом WPF
    /// и слоем доступа к данным.
    /// Содержит команды поиска, выдачи, возврата книг,
    /// работы со штрафами, должниками и рекомендациями.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly LibraryRepository _repository;

        private string _searchText;
        private string _loanBookIdText;
        private string _loanReaderIdText;
        private string _returnLoanIdText;
        private string _payFineReaderIdText;
        private string _recommendationBookIdText;

        public MainViewModel()
        {
            _repository = new LibraryRepository();

            SearchCommand = new RelayCommand(_ => SearchBooks());
            LoanBookCommand = new RelayCommand(_ => LoanBook());
            ReturnBookCommand = new RelayCommand(_ => ReturnBook());
            LoadDebtorsCommand = new RelayCommand(_ => LoadDebtors());
            PayFinesCommand = new RelayCommand(_ => PayFines());
            LoadRecommendationsCommand = new RelayCommand(_ => LoadRecommendations());

            SearchBooks();
        }

        public ObservableCollection<Book> Books { get; set; } = new ObservableCollection<Book>();
        public ObservableCollection<Reader> Debtors { get; set; } = new ObservableCollection<Reader>();
        public ObservableCollection<Book> RecommendedBooks { get; set; } = new ObservableCollection<Book>();

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public string LoanBookIdText
        {
            get => _loanBookIdText;
            set
            {
                _loanBookIdText = value;
                OnPropertyChanged();
            }
        }

        public string LoanReaderIdText
        {
            get => _loanReaderIdText;
            set
            {
                _loanReaderIdText = value;
                OnPropertyChanged();
            }
        }

        public string ReturnLoanIdText
        {
            get => _returnLoanIdText;
            set
            {
                _returnLoanIdText = value;
                OnPropertyChanged();
            }
        }

        public string PayFineReaderIdText
        {
            get => _payFineReaderIdText;
            set
            {
                _payFineReaderIdText = value;
                OnPropertyChanged();
            }
        }
        public string RecommendationBookIdText
        {
            get => _recommendationBookIdText;
            set
            {
                _recommendationBookIdText = value;
                OnPropertyChanged();
            }
        }

        public ICommand SearchCommand { get; }
        public ICommand LoanBookCommand { get; }
        public ICommand ReturnBookCommand { get; }
        public ICommand LoadDebtorsCommand { get; }
        public ICommand PayFinesCommand { get; }
        public ICommand LoadRecommendationsCommand { get; }

        /// <summary>
        /// Выполняет поиск книг по названию или автору
        /// и обновляет коллекцию Books,
        /// отображаемую в интерфейсе.
        /// </summary>
        private void SearchBooks()
        {
            var books = _repository.SearchBooks(SearchText);

            Books.Clear();

            foreach (var book in books)
            {
                Books.Add(book);
            }
        }

        /// <summary>
        /// Выдаёт книгу выбранному читателю.
        /// Проверяет корректность введённых идентификаторов
        /// и обновляет список книг после успешной выдачи.
        /// </summary>
        private void LoanBook()
        {
            if (!int.TryParse(LoanBookIdText, out int bookId) || !int.TryParse(LoanReaderIdText, out int readerId))
            {
                MessageBox.Show("Введите корректные числовые ID книги и читателя.");
                return;
            }

            try
            {
                _repository.LoanBook(bookId, readerId);
                MessageBox.Show("Книга успешно выдана.");
                SearchBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выдачи: {ex.Message}");
            }
        }

        /// <summary>
        /// Выполняет возврат книги по идентификатору выдачи.
        /// При необходимости начисляет штраф
        /// и обновляет список должников.
        /// </summary>
        private void ReturnBook()
        {
            if (!int.TryParse(ReturnLoanIdText, out int loanId))
            {
                MessageBox.Show("Введите корректный числовой ID выдачи.");
                return;
            }

            try
            {
                _repository.ReturnBook(loanId);
                MessageBox.Show("Книга успешно возвращена.");
                SearchBooks();
                LoadDebtors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка возврата: {ex.Message}");
            }
        }

        /// <summary>
        /// Оплачивает все неоплаченные штрафы читателя
        /// и обновляет список должников.
        /// </summary>
        private void PayFines()
        {
            if (!int.TryParse(PayFineReaderIdText, out int readerId))
            {
                MessageBox.Show("Введите корректный числовой ID читателя.");
                return;
            }

            try
            {
                _repository.PayAllFines(readerId);

                MessageBox.Show("Штрафы оплачены. Читатель разблокирован.");
                LoadDebtors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Загружает список читателей-должников
        /// с просроченными книгами или неоплаченными штрафами.
        /// </summary>
        private void LoadDebtors()
        {
            var debtors = _repository.GetDebtors();

            Debtors.Clear();

            foreach (var debtor in debtors)
            {
                Debtors.Add(debtor);
            }

            MessageBox.Show($"Найдено должников: {Debtors.Count}");
        }

        /// <summary>
        /// Загружает рекомендации книг на основе истории выдач.
        /// Для выбранной книги подбираются книги,
        /// которые часто брали вместе с ней другие читатели.
        /// </summary>
        private void LoadRecommendations()
        {
            if (!int.TryParse(RecommendationBookIdText,out int bookId))
            {
                MessageBox.Show("Введите корректный ID книги.");
                return;
            }

            try
            {
                var service = new RecommendationService();

                var recommendations = service.GetTopSimilarBooks(bookId);

                RecommendedBooks.Clear();

                foreach (var book in recommendations)
                {
                    RecommendedBooks.Add(book);
                }

                if (RecommendedBooks.Count == 0)
                {
                    MessageBox.Show("Для этой книги пока нет рекомендаций.");
                }
                else
                {
                    MessageBox.Show($"Найдено рекомендаций: {RecommendedBooks.Count}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка рекомендаций: {ex.Message}");
            }
        }
    }
}