using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class AddTicketViewModel : BaseViewModel
    {
        private readonly string _sessionId;
        private readonly TicketRepository _ticketRepository;
        private readonly SessionRepository _sessionRepository;
        private readonly HallRepository _hallRepository;

        private string _visitorName;
        private string _seatNumber;
        private int _maxSeats;
        private bool _isLoading;

        // Свойства для ошибок
        private string _visitorNameError;
        private string _seatNumberError;

        public string VisitorName
        {
            get => _visitorName;
            set
            {
                // Ограничение длины до 50 символов
                if (value != null && value.Length > 50)
                    value = value.Substring(0, 50);

                SetProperty(ref _visitorName, value);
                ValidateVisitorName();
            }
        }

        public string SeatNumber
        {
            get => _seatNumber;
            set
            {
                // Ограничиваем ввод только цифрами
                if (!string.IsNullOrEmpty(value) && !int.TryParse(value, out _))
                    return;

                // Ограничение длины до 3 символов (максимум 999 мест)
                if (value != null && value.Length > 3)
                    value = value.Substring(0, 3);

                SetProperty(ref _seatNumber, value);
                ValidateSeatNumber();
            }
        }

        public int MaxSeats
        {
            get => _maxSeats;
            set => SetProperty(ref _maxSeats, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                OnPropertyChanged(nameof(ControlsEnabled));
                OnPropertyChanged(nameof(ProgressBarVisibility));
            }
        }

        public bool ControlsEnabled => !IsLoading;
        public Visibility ProgressBarVisibility => IsLoading ? Visibility.Visible : Visibility.Collapsed;

        // Свойства ошибок
        public string VisitorNameError
        {
            get => _visitorNameError;
            set
            {
                SetProperty(ref _visitorNameError, value);
                OnPropertyChanged(nameof(VisitorNameErrorVisibility));
            }
        }

        public string SeatNumberError
        {
            get => _seatNumberError;
            set
            {
                SetProperty(ref _seatNumberError, value);
                OnPropertyChanged(nameof(SeatNumberErrorVisibility));
            }
        }

        // Свойства видимости ошибок
        public Visibility VisitorNameErrorVisibility =>
            string.IsNullOrEmpty(VisitorNameError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility SeatNumberErrorVisibility =>
            string.IsNullOrEmpty(SeatNumberError) ? Visibility.Collapsed : Visibility.Visible;

        // Общее наличие ошибок
        public bool HasErrors =>
            !string.IsNullOrEmpty(VisitorNameError) ||
            !string.IsNullOrEmpty(SeatNumberError);

        public ICommand AddCommand { get; }
        public ICommand CancelCommand { get; }

        public AddTicketViewModel(string sessionId)
        {
            _sessionId = sessionId;
            _ticketRepository = new TicketRepository();
            _sessionRepository = new SessionRepository();
            _hallRepository = new HallRepository();

            AddCommand = new RelayCommand(AddTicket, CanAddTicket);
            CancelCommand = new RelayCommand(Cancel);

            LoadSessionData();
        }

        private async void LoadSessionData()
        {
            IsLoading = true;
            try
            {
                var session = await _sessionRepository.GetSessionByIdAsync(_sessionId);
                if (session != null)
                {
                    var hall = await _hallRepository.GetHallByIdAsync(session.HallId);
                    if (hall != null)
                    {
                        MaxSeats = hall.Seats;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private bool CanAddTicket(object parameter)
        {
            ValidateAll();
            return !IsLoading && !HasErrors;
        }

        // Валидация всех полей
        private void ValidateAll()
        {
            ValidateVisitorName();
            ValidateSeatNumber();
        }

        // Методы валидации
        private void ValidateVisitorName()
        {
            if (string.IsNullOrWhiteSpace(VisitorName))
            {
                VisitorNameError = "Введите имя посетителя";
            }
            else if (VisitorName.Length > 50)
            {
                VisitorNameError = "Имя не должно превышать 50 символов";
            }
            else
            {
                VisitorNameError = string.Empty;
            }
        }

        private void ValidateSeatNumber()
        {
            if (string.IsNullOrWhiteSpace(SeatNumber))
            {
                SeatNumberError = "Введите номер места";
                return;
            }

            if (!int.TryParse(SeatNumber, out int seat))
            {
                SeatNumberError = "Номер места должен быть числом";
                return;
            }

            if (seat <= 0)
            {
                SeatNumberError = "Номер места должен быть положительным";
            }
            else if (seat > MaxSeats)
            {
                SeatNumberError = $"Номер места не может превышать {MaxSeats}";
            }
            else
            {
                SeatNumberError = string.Empty;
            }
        }

        private async void AddTicket(object parameter)
        {
            ValidateAll();
            if (HasErrors) return;

            IsLoading = true;
            try
            {
                int seatNumber = int.Parse(SeatNumber);

                // Проверка на дублирование места
                var tickets = await _ticketRepository.GetTicketsBySessionAsync(_sessionId);
                if (tickets.Any(t => t.SeatNumber == seatNumber))
                {
                    SeatNumberError = $"Место {seatNumber} уже занято";
                    OnPropertyChanged(nameof(SeatNumberErrorVisibility));
                    return;
                }

                var ticket = new Ticket
                {
                    SessionId = _sessionId,
                    VisitorName = VisitorName.Trim(),
                    SeatNumber = seatNumber,
                    PurchaseDate = DateTime.Now,
                    Price = await GetTicketPrice()
                };

                await _ticketRepository.AddTicketAsync(ticket);
                MessageBox.Show("Билет успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                CloseWindow(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task<decimal> GetTicketPrice()
        {
            var session = await _sessionRepository.GetSessionByIdAsync(_sessionId);
            return session?.TicketPrice ?? 0;
        }

        private void Cancel(object parameter)
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool dialogResult)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window.DataContext == this)
                    {
                        window.DialogResult = dialogResult;
                        window.Close();
                        break;
                    }
                }
            });
        }
    }
}