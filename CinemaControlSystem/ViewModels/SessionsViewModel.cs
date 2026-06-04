using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System;
using System.Linq;
using CinemaManagementApp.Views;

namespace CinemaManagementApp.ViewModels
{
    public class SessionsViewModel : INotifyPropertyChanged
    {
        private readonly SessionRepository _sessionRepository;
        private readonly MovieRepository _movieRepository;
        private readonly HallRepository _hallRepository;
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

        public ICommand AddSessionCommand { get; }

        public SessionsViewModel()
        {
            _sessionRepository = new SessionRepository();
            _movieRepository = new MovieRepository();
            _hallRepository = new HallRepository();

            Sessions = new ObservableCollection<SessionDisplay>();
            AddSessionCommand = new RelayCommand(AddSession);
            LoadSessions();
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
                System.Windows.MessageBox.Show($"Ошибка при загрузке сеансов: {ex.Message}", "Ошибка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void AddSession(object parameter)
        {
            var addSessionView = new AddSessionView();
            if (addSessionView.ShowDialog() == true)
            {
                LoadSessions(); // Обновляем список после добавления
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}