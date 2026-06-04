using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using CinemaManagementApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly SessionRepository _sessionRepository;
        private readonly MovieRepository _movieRepository;
        private readonly HallRepository _hallRepository;
        private SessionDisplay _selectedSession;

        // Для отслеживания открытых немодальных окон
        private static readonly Dictionary<Type, Window> _openWindows = new Dictionary<Type, Window>();

        // Для отслеживания открытых модальных окон
        private bool _isAddSessionWindowOpen;
        private bool _isAddTicketWindowOpen;
        private bool _isTicketsViewWindowOpen;

        private ObservableCollection<SessionDisplay> _sessions;
        public ObservableCollection<SessionDisplay> Sessions
        {
            get => _sessions;
            set
            {
                _sessions = value;
                OnPropertyChanged(nameof(Sessions));
            }
        }

        public ICommand ManageMoviesCommand { get; }
        public ICommand ManageHallsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand AddSessionCommand { get; }
        public ICommand ViewTicketsCommand { get; }
        public ICommand DeleteSessionCommand { get; }
        public ICommand AddTicketCommand { get; }
        public ICommand HelpCommand { get; }
        public bool IsSessionSelected => SelectedSession != null;

        public MainWindowViewModel()
        {
            _sessionRepository = new SessionRepository();
            _movieRepository = new MovieRepository();
            _hallRepository = new HallRepository();
            AddTicketCommand = new RelayCommand(AddTicket);
            ViewTicketsCommand = new RelayCommand(ViewTickets);
            LogoutCommand = new RelayCommand(Logout);
            HelpCommand = new RelayCommand(OpenHelpSystem);

            Sessions = new ObservableCollection<SessionDisplay>();

            ManageMoviesCommand = new RelayCommand(ManageMovies);
            ManageHallsCommand = new RelayCommand(ManageHalls);
            AddSessionCommand = new RelayCommand(AddSession);
            DeleteSessionCommand = new RelayCommand(DeleteSession, CanDeleteSession);

            LoadSessions();
        }

        private void OpenHelpSystem(object parameter)
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string helpFilePath = System.IO.Path.Combine(basePath, "other", "Cinema.hnd");

                if (System.IO.File.Exists(helpFilePath))
                {
                    Process.Start(new ProcessStartInfo(helpFilePath) { UseShellExecute = true });
                }
                else
                {
                    var searchPaths = new List<string>
            {
                System.IO.Path.Combine(basePath, "Cinema.hnd"),
                System.IO.Path.Combine(basePath, "other", "Cinema.hnd"),
            };

                    string message = "Файл справочной системы не найден. Искали по путям:\n";
                    message += string.Join("\n", searchPaths);

                    MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при открытии справки: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void Logout(object parameter)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Application.Current.MainWindow.Close();
            });
        }

        private bool CanDeleteSession(object parameter) => IsSessionSelected;

        private async void DeleteSession(object parameter)
        {
            if (SelectedSession == null) return;

            var result = MessageBox.Show($"Вы действительно хотите удалить сеанс фильма '{SelectedSession.MovieTitle}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var sessionRepository = new SessionRepository();
                    await sessionRepository.DeleteSessionAsync(SelectedSession.SessionId);

                    // Удалить связанные билеты
                    var ticketRepository = new TicketRepository();
                    var tickets = await ticketRepository.GetTicketsBySessionAsync(SelectedSession.SessionId);
                    foreach (var ticket in tickets)
                    {
                        await ticketRepository.DeleteTicketAsync(ticket.TicketId);
                    }

                    MessageBox.Show("Сеанс и связанные билеты успешно удалены!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновить список сеансов
                    LoadSessions();
                    SelectedSession = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении сеанса: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ViewTickets(object parameter)
        {
            if (SelectedSession == null || _isTicketsViewWindowOpen) return;

            try
            {
                _isTicketsViewWindowOpen = true;
                var ticketsView = new TicketsView(SelectedSession.SessionId);

                ticketsView.Closed += (s, e) =>
                {
                    _isTicketsViewWindowOpen = false;
                };

                ticketsView.ShowDialog();
            }
            catch
            {
                _isTicketsViewWindowOpen = false;
                throw;
            }
        }

        private void AddTicket(object parameter)
        {
            if (SelectedSession == null || _isAddTicketWindowOpen) return;

            try
            {
                _isAddTicketWindowOpen = true;
                var addTicketView = new AddTicketView(SelectedSession.SessionId);

                addTicketView.Closed += (s, e) =>
                {
                    _isAddTicketWindowOpen = false;
                };

                addTicketView.ShowDialog();
            }
            catch
            {
                _isAddTicketWindowOpen = false;
                throw;
            }
        }

        private async void LoadSessions()
        {
            try
            {
                var sessions = await _sessionRepository.GetSessionsAsync();
                var movies = await _movieRepository.GetMoviesAsync();
                var halls = await _hallRepository.GetHallsAsync();

                var sessionDisplays = sessions.Select(s => new SessionDisplay
                {
                    SessionId = s.SessionId,
                    MovieTitle = movies.FirstOrDefault(m => m.MovieId == s.MovieId)?.Title ?? "Неизвестный фильм",
                    HallName = halls.FirstOrDefault(h => h.HallId == s.HallId)?.Name ?? "Неизвестный зал",
                    DateTime = s.DateTime,
                    TicketPrice = s.TicketPrice
                }).ToList();

                Sessions.Clear();
                foreach (var session in sessionDisplays)
                {
                    Sessions.Add(session);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сеансов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddSession(object parameter)
        {
            if (_isAddSessionWindowOpen) return;

            try
            {
                _isAddSessionWindowOpen = true;
                var addSessionView = new AddSessionView();

                addSessionView.Closed += (s, e) =>
                {
                    _isAddSessionWindowOpen = false;

                    // Обновляем список после закрытия окна
                    if (addSessionView.DialogResult == true)
                        LoadSessions();
                };

                addSessionView.ShowDialog();
            }
            catch
            {
                _isAddSessionWindowOpen = false;
                throw;
            }
        }

        private void ManageMovies(object parameter)
        {
            ShowOrActivateWindow<MoviesView>();
        }

        private void ManageHalls(object parameter)
        {
            ShowOrActivateWindow<HallsView>();
        }

        private void ShowOrActivateWindow<T>() where T : Window, new()
        {
            // Проверяем, открыто ли окно этого типа
            if (_openWindows.TryGetValue(typeof(T), out Window window))
            {
                // Если окно существует, активируем его
                if (window.IsLoaded)
                {
                    window.Activate();

                    // Если окно свернуто - разворачиваем
                    if (window.WindowState == WindowState.Minimized)
                        window.WindowState = WindowState.Normal;

                    return;
                }
                else
                {
                    // Если окно было закрыто, удаляем из словаря
                    _openWindows.Remove(typeof(T));
                }
            }

            // Создаем новое окно
            var newWindow = new T();
            newWindow.Closed += (s, e) => _openWindows.Remove(typeof(T));

            _openWindows[typeof(T)] = newWindow;
            newWindow.Show();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public SessionDisplay SelectedSession
        {
            get => _selectedSession;
            set
            {
                _selectedSession = value;
                OnPropertyChanged(nameof(SelectedSession));
                OnPropertyChanged(nameof(IsSessionSelected));
            }
        }
    }
}