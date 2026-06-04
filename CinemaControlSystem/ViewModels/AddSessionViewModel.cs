using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class AddSessionViewModel : BaseViewModel
    {
        private readonly SessionRepository _sessionRepository;
        private readonly MovieRepository _movieRepository;
        private readonly HallRepository _hallRepository;

        private ObservableCollection<Movie> _movies;
        private ObservableCollection<Hall> _halls;
        private string _movieId;
        private string _hallId;
        private DateTime _dateTime = DateTime.Now;
        private bool _isLoading;
        private DateTime _selectedDate = DateTime.Today;
        private TimeSpan _selectedTime = DateTime.Now.TimeOfDay;

        // Свойства для ошибок
        private string _movieError;
        private string _hallError;
        private string _ticketPriceError;
        private string _dateTimeError;

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                SetProperty(ref _selectedDate, value);
                
            }
        }

        public TimeSpan SelectedTime
        {
            get => _selectedTime;
            set
            {
                SetProperty(ref _selectedTime, value);
                
            }
        }

        public ObservableCollection<Movie> Movies
        {
            get => _movies;
            set => SetProperty(ref _movies, value);
        }

        public ObservableCollection<Hall> Halls
        {
            get => _halls;
            set => SetProperty(ref _halls, value);
        }

        public string MovieId
        {
            get => _movieId;
            set
            {
                if (SetProperty(ref _movieId, value))
                {
                    Debug.WriteLine($"MovieId set to: {value}");
                    ValidateMovie();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string HallId
        {
            get => _hallId;
            set
            {
                if (SetProperty(ref _hallId, value))
                {
                    Debug.WriteLine($"HallId set to: {value}");
                    ValidateHall();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public DateTime DateTime
        {
            get => _dateTime;
            set => SetProperty(ref _dateTime, value);
        }

        private string _ticketPrice = "7";
        public string TicketPrice
        {
            get => _ticketPrice;
            set
            {
                // Ограничение длины (максимум 7 символов: 5 до запятой, запятая, 2 после)
                if (value != null && value.Length > 7)
                    value = value.Substring(0, 7);

                // Замена точки на запятую для корректного формата
                value = value?.Replace('.', ',');

                if (SetProperty(ref _ticketPrice, value))
                {
                    Debug.WriteLine($"TicketPrice set to: {value}");
                    ValidateTicketPrice();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                {
                    Debug.WriteLine($"IsLoading set to: {value}");
                    OnPropertyChanged(nameof(ControlsEnabled));
                    OnPropertyChanged(nameof(ProgressBarVisibility));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool ControlsEnabled => !IsLoading;
        public Visibility ProgressBarVisibility => IsLoading ? Visibility.Visible : Visibility.Collapsed;

        // Свойства ошибок
        public string MovieError
        {
            get => _movieError;
            set
            {
                SetProperty(ref _movieError, value);
                OnPropertyChanged(nameof(MovieErrorVisibility));
            }
        }

        public string HallError
        {
            get => _hallError;
            set
            {
                SetProperty(ref _hallError, value);
                OnPropertyChanged(nameof(HallErrorVisibility));
            }
        }

        public string TicketPriceError
        {
            get => _ticketPriceError;
            set
            {
                SetProperty(ref _ticketPriceError, value);
                OnPropertyChanged(nameof(TicketPriceErrorVisibility));
            }
        }

        public string DateTimeError
        {
            get => _dateTimeError;
            set
            {
                SetProperty(ref _dateTimeError, value);
                OnPropertyChanged(nameof(DateTimeErrorVisibility));
            }
        }

        // Свойства видимости ошибок
        public Visibility MovieErrorVisibility =>
            string.IsNullOrEmpty(MovieError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility HallErrorVisibility =>
            string.IsNullOrEmpty(HallError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility TicketPriceErrorVisibility =>
            string.IsNullOrEmpty(TicketPriceError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility DateTimeErrorVisibility =>
            string.IsNullOrEmpty(DateTimeError) ? Visibility.Collapsed : Visibility.Visible;

        // Общее наличие ошибок
        public bool HasErrors =>
            !string.IsNullOrEmpty(MovieError) ||
            !string.IsNullOrEmpty(HallError) ||
            !string.IsNullOrEmpty(TicketPriceError) ||
            !string.IsNullOrEmpty(DateTimeError);

        public ICommand AddCommand { get; }
        public ICommand CancelCommand { get; }

        public AddSessionViewModel()
        {
            _sessionRepository = new SessionRepository();
            _movieRepository = new MovieRepository();
            _hallRepository = new HallRepository();

            Movies = new ObservableCollection<Movie>();
            Halls = new ObservableCollection<Hall>();

            AddCommand = new RelayCommand(AddSession, CanAddSession);
            CancelCommand = new RelayCommand(Cancel);

            LoadData();
        }

        private async void LoadData()
        {
            IsLoading = true;
            Debug.WriteLine("LoadData started");
            try
            {
                var movies = await _movieRepository.GetMoviesAsync() ?? new List<Movie>();
                var halls = await _hallRepository.GetHallsAsync() ?? new List<Hall>();

                Debug.WriteLine($"Loaded {movies.Count} movies, {halls.Count} halls");

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    Movies.Clear();
                    foreach (var movie in movies)
                    {
                        Movies.Add(movie);
                        Debug.WriteLine($"Added movie: ID={movie.MovieId}, Title={movie.Title}");
                    }

                    Halls.Clear();
                    foreach (var hall in halls)
                    {
                        Halls.Add(hall);
                        Debug.WriteLine($"Added hall: ID={hall.HallId}, Name={hall.Name}");
                    }

                    if (!movies.Any() || !halls.Any())
                    {
                        MessageBox.Show("Не удалось загрузить фильмы или залы. Пожалуйста, добавьте данные в систему.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                    }

                    if (Movies.Any() && string.IsNullOrEmpty(MovieId))
                    {
                        MovieId = Movies[0].MovieId;
                        Debug.WriteLine($"Initial MovieId set to: {MovieId}");
                    }
                    else if (!Movies.Any())
                    {
                        Debug.WriteLine("No movies available to set MovieId");
                    }

                    if (Halls.Any() && string.IsNullOrEmpty(HallId))
                    {
                        HallId = Halls[0].HallId;
                        Debug.WriteLine($"Initial HallId set to: {HallId}");
                    }
                    else if (!Halls.Any())
                    {
                        Debug.WriteLine("No halls available to set HallId");
                    }

                    CommandManager.InvalidateRequerySuggested();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Debug.WriteLine($"LoadData error: {ex}");
            }
            finally
            {
                IsLoading = false;
                Debug.WriteLine($"LoadData completed. CanExecute: {CanAddSession(null)}");
            }
        }

        private bool CanAddSession(object parameter)
        {
            ValidateAll();
            bool canExecute = !IsLoading && !HasErrors;

            Debug.WriteLine($"CanAddSession: IsLoading={IsLoading}, " +
                            $"MovieId={(string.IsNullOrEmpty(MovieId) ? "empty" : MovieId)}, " +
                            $"HallId={(string.IsNullOrEmpty(HallId) ? "empty" : HallId)}, " +
                            $"TicketPrice={TicketPrice}, CanExecute={canExecute}");

            return canExecute;
        }

        // Валидация всех полей
        private void ValidateAll()
        {
            ValidateMovie();
            ValidateHall();
            ValidateTicketPrice();
            
        }

        // Методы валидации
        private void ValidateMovie()
        {
            if (string.IsNullOrWhiteSpace(MovieId))
                MovieError = "Выберите фильм";
            else
                MovieError = string.Empty;
        }

        private void ValidateHall()
        {
            if (string.IsNullOrWhiteSpace(HallId))
                HallError = "Выберите зал";
            else
                HallError = string.Empty;
        }

        private void ValidateTicketPrice()
        {
            if (string.IsNullOrWhiteSpace(TicketPrice))
            {
                TicketPriceError = "Введите цену билета";
                return;
            }

            // Проверка формата числа
            if (!decimal.TryParse(TicketPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
            {
                TicketPriceError = "Некорректный формат цены";
                return;
            }

            // Проверка диапазона
            if (price <= 0)
                TicketPriceError = "Цена должна быть положительной";
            else if (price > 20.00m)
                TicketPriceError = "Цена не может превышать 20.00 BYN";
            else
                TicketPriceError = string.Empty;
        }

        private async void AddSession(object parameter)
        {
            ValidateAll();
            if (HasErrors) return;

            IsLoading = true;

            // Объединяем дату и время
            DateTime sessionDateTime = SelectedDate.Date + SelectedTime;

            Debug.WriteLine($"AddSession: MovieId={MovieId}, HallId={HallId}, DateTime={sessionDateTime}, TicketPrice={TicketPrice}");
            try
            {
                // Преобразуем цену с учетом культурных особенностей
                decimal ticketPrice = decimal.Parse(TicketPrice, CultureInfo.InvariantCulture);

                var session = new Session
                {
                    SessionId = Guid.NewGuid().ToString(),
                    MovieId = MovieId,
                    HallId = HallId,
                    DateTime = sessionDateTime,
                    TicketPrice = ticketPrice
                };

                await _sessionRepository.AddSessionAsync(session);
                MessageBox.Show("Сеанс успешно добавлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                CloseWindow(true);
            }
            catch (FormatException)
            {
                TicketPriceError = "Некорректный формат цены";
                OnPropertyChanged(nameof(TicketPriceErrorVisibility));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении сеанса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Debug.WriteLine($"AddSession error: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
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