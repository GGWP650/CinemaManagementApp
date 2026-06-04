using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using CinemaManagementApp.Views;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class MoviesViewModel : INotifyPropertyChanged
    {
        private readonly MovieRepository _movieRepository;
        private ObservableCollection<Movie> _movies;
        private Movie _selectedMovie;

        public ObservableCollection<Movie> Movies
        {
            get => _movies;
            set
            {
                _movies = value;
                OnPropertyChanged(nameof(Movies));
            }
        }

        public Movie SelectedMovie
        {
            get => _selectedMovie;
            set
            {
                _selectedMovie = value;
                OnPropertyChanged(nameof(SelectedMovie));
                OnPropertyChanged(nameof(IsMovieSelected));
            }
        }

        public bool IsMovieSelected => SelectedMovie != null;

        public ICommand AddMovieCommand { get; }
        public ICommand DeleteMovieCommand { get; }

        public MoviesViewModel()
        {
            _movieRepository = new MovieRepository();
            Movies = new ObservableCollection<Movie>();

            AddMovieCommand = new RelayCommand(AddMovie);
            DeleteMovieCommand = new RelayCommand(DeleteMovie, CanDeleteMovie);

            LoadMovies();
        }

        private async void LoadMovies()
        {
            var movies = await _movieRepository.GetMoviesAsync();
            Movies = new ObservableCollection<Movie>(movies);
        }

        private void AddMovie(object parameter)
        {
            var addMovieView = new AddMovieView();
            if (addMovieView.ShowDialog() == true)
            {
                LoadMovies();
            }
        }

        private bool CanDeleteMovie(object parameter) => IsMovieSelected;

        private async void DeleteMovie(object parameter)
        {
            if (SelectedMovie == null) return;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить фильм '{SelectedMovie.Title}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _movieRepository.DeleteMovieAsync(SelectedMovie.MovieId);
                    Movies.Remove(SelectedMovie);
                    SelectedMovie = null;

                    MessageBox.Show("Фильм успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении фильма: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}