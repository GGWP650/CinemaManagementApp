using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class AddMovieViewModel : BaseViewModel
    {
        private readonly MovieRepository _movieRepository;
        private bool _isLoading;

        private string _title;
        private string _description;
        private string _duration;
        private string _genre;

        private string _titleError;
        private string _durationError;
        private string _genreError;

        public string Title
        {
            get => _title;
            set
            {
                // Ограничение длины до 15 символов
                if (value != null && value.Length > 30)
                    value = value.Substring(0, 30);

                SetProperty(ref _title, value);
                ValidateTitle();
            }
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Duration
        {
            get => _duration;
            set
            {
                // Ограничение длины до 3 символов (максимум 999)
                if (value != null && value.Length > 3)
                    value = value.Substring(0, 3);

                SetProperty(ref _duration, value);
                ValidateDuration();
            }
        }

        public string Genre
        {
            get => _genre;
            set
            {
                // Ограничение длины до 50 символов
                if (value != null && value.Length > 50)
                    value = value.Substring(0, 50);

                SetProperty(ref _genre, value);
                ValidateGenre();
            }
        }

        public string TitleError
        {
            get => _titleError;
            set => SetProperty(ref _titleError, value);
        }

        public string DurationError
        {
            get => _durationError;
            set => SetProperty(ref _durationError, value);
        }

        public string GenreError
        {
            get => _genreError;
            set => SetProperty(ref _genreError, value);
        }

        public Visibility TitleErrorVisibility =>
            string.IsNullOrEmpty(TitleError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility DurationErrorVisibility =>
            string.IsNullOrEmpty(DurationError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility GenreErrorVisibility =>
            string.IsNullOrEmpty(GenreError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility ProgressBarVisibility =>
            IsLoading ? Visibility.Visible : Visibility.Collapsed;

        public bool HasErrors =>
            !string.IsNullOrEmpty(TitleError) ||
            !string.IsNullOrEmpty(DurationError) ||
            !string.IsNullOrEmpty(GenreError);

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                OnPropertyChanged(nameof(ProgressBarVisibility));
            }
        }

        public ICommand AddCommand { get; }

        public AddMovieViewModel()
        {
            _movieRepository = new MovieRepository();
            AddCommand = new RelayCommand(AddMovie, CanAddMovie);
        }

        private bool CanAddMovie(object parameter)
        {
            ValidateAll();
            return !IsLoading && !HasErrors;
        }

        private void ValidateAll()
        {
            ValidateTitle();
            ValidateDuration();
            ValidateGenre();
        }

        private void ValidateTitle()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                TitleError = "Название фильма обязательно";
            }
            else if (Title.Length > 40) // Обновлено ограничение до 15 символов
            {
                TitleError = "Название не должно превышать 40 символов";
            }
            else
            {
                TitleError = string.Empty;
            }
            OnPropertyChanged(nameof(TitleErrorVisibility));
        }

        private void ValidateDuration()
        {
            if (string.IsNullOrWhiteSpace(Duration))
            {
                DurationError = "Длительность обязательна";
            }
            else if (!int.TryParse(Duration, out int dur))
            {
                DurationError = "Длительность должна быть числом";
            }
            else if (dur <= 0)
            {
                DurationError = "Длительность должна быть положительной";
            }
            else if (dur > 600)
            {
                DurationError = "Длительность не может превышать 10 часов";
            }
            else
            {
                DurationError = string.Empty;
            }
            OnPropertyChanged(nameof(DurationErrorVisibility));
        }

        private void ValidateGenre()
        {
            if (string.IsNullOrWhiteSpace(Genre))
            {
                GenreError = "Жанр обязателен";
            }
            else if (Genre.Length > 50)
            {
                GenreError = "Жанр не должен превышать 50 символов";
            }
            else
            {
                GenreError = string.Empty;
            }
            OnPropertyChanged(nameof(GenreErrorVisibility));
        }

        private async void AddMovie(object parameter)
        {
            ValidateAll();
            if (HasErrors) return;

            IsLoading = true;
            try
            {
                var movie = new Movie
                {
                    Title = Title.Trim(),
                    Description = Description?.Trim(),
                    Duration = int.Parse(Duration),
                    Genre = Genre.Trim()
                };

                await _movieRepository.AddMovieAsync(movie);
                CloseWindow(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении фильма: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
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