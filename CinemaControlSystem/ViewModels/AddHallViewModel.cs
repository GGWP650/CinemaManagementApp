using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class AddHallViewModel : BaseViewModel
    {
        private readonly HallRepository _hallRepository;
        private bool _isLoading;

        private string _name;
        private string _seats;

        private string _nameError;
        private string _seatsError;

        public string Name
        {
            get => _name;
            set
            {
                // Ограничение длины до 15 символов
                if (value != null && value.Length > 15)
                    value = value.Substring(0, 15);

                SetProperty(ref _name, value);
                ValidateName();
            }
        }

        public string Seats
        {
            get => _seats;
            set
            {
                // Ограничение длины до 3 символов (максимум 999)
                if (value != null && value.Length > 3)
                    value = value.Substring(0, 3);

                SetProperty(ref _seats, value);
                ValidateSeats();
            }
        }

        public string NameError
        {
            get => _nameError;
            set => SetProperty(ref _nameError, value);
        }

        public string SeatsError
        {
            get => _seatsError;
            set => SetProperty(ref _seatsError, value);
        }

        public Visibility NameErrorVisibility =>
            string.IsNullOrEmpty(NameError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility SeatsErrorVisibility =>
            string.IsNullOrEmpty(SeatsError) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility ProgressBarVisibility =>
            IsLoading ? Visibility.Visible : Visibility.Collapsed;

        public bool HasErrors =>
            !string.IsNullOrEmpty(NameError) ||
            !string.IsNullOrEmpty(SeatsError);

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

        public AddHallViewModel()
        {
            _hallRepository = new HallRepository();
            AddCommand = new RelayCommand(AddHall, CanAddHall);
        }

        private bool CanAddHall(object parameter)
        {
            ValidateAll();
            return !IsLoading && !HasErrors;
        }

        private void ValidateAll()
        {
            ValidateName();
            ValidateSeats();
        }

        private void ValidateName()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                NameError = "Название зала обязательно";
            }
            else if (Name.Length > 15)
            {
                NameError = "Название не должно превышать 15 символов";
            }
            else
            {
                NameError = string.Empty;
            }
            OnPropertyChanged(nameof(NameErrorVisibility));
        }

        private void ValidateSeats()
        {
            if (string.IsNullOrWhiteSpace(Seats))
            {
                SeatsError = "Количество мест обязательно";
            }
            else if (!int.TryParse(Seats, out int seats))
            {
                SeatsError = "Количество мест должно быть числом";
            }
            else if (seats <= 0)
            {
                SeatsError = "Количество мест должно быть положительным";
            }
            else if (seats > 999)
            {
                SeatsError = "Количество мест не может превышать 999";
            }
            else
            {
                SeatsError = string.Empty;
            }
            OnPropertyChanged(nameof(SeatsErrorVisibility));
        }

        private async void AddHall(object parameter)
        {
            ValidateAll();
            if (HasErrors) return;

            IsLoading = true;
            try
            {
                var hall = new Hall
                {
                    Name = Name.Trim(),
                    Seats = int.Parse(Seats)
                };

                await _hallRepository.AddHallAsync(hall);
                CloseWindow(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении зала: {ex.Message}", "Ошибка",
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