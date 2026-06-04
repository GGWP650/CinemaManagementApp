using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using CinemaManagementApp.Views;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class HallsViewModel : INotifyPropertyChanged
    {
        private readonly HallRepository _hallRepository;
        private ObservableCollection<Hall> _halls;
        private Hall _selectedHall;

        public ObservableCollection<Hall> Halls
        {
            get => _halls;
            set
            {
                _halls = value;
                OnPropertyChanged(nameof(Halls));
            }
        }

        public Hall SelectedHall
        {
            get => _selectedHall;
            set
            {
                _selectedHall = value;
                OnPropertyChanged(nameof(SelectedHall));
                OnPropertyChanged(nameof(IsHallSelected));
            }
        }

        public bool IsHallSelected => SelectedHall != null;

        public ICommand AddHallCommand { get; }
        public ICommand DeleteHallCommand { get; }

        public HallsViewModel()
        {
            _hallRepository = new HallRepository();
            Halls = new ObservableCollection<Hall>();

            AddHallCommand = new RelayCommand(AddHall);
            DeleteHallCommand = new RelayCommand(DeleteHall, CanDeleteHall);

            LoadHalls();
        }

        private async void LoadHalls()
        {
            try
            {
                var halls = await _hallRepository.GetHallsAsync();
                Halls = new ObservableCollection<Hall>(halls);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке залов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddHall(object parameter)
        {
            var addHallView = new AddHallView();
            if (addHallView.ShowDialog() == true)
            {
                LoadHalls();
            }
        }

        private bool CanDeleteHall(object parameter) => IsHallSelected;

        private async void DeleteHall(object parameter)
        {
            if (SelectedHall == null) return;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить зал '{SelectedHall.Name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Проверка на связанные сеансы
                    var sessionRepo = new SessionRepository();
                    var sessions = await sessionRepo.GetSessionsByHallAsync(SelectedHall.HallId);

                    if (sessions.Any())
                    {
                        MessageBox.Show("Невозможно удалить зал, так как есть связанные сеансы",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Удаление зала
                    await _hallRepository.DeleteHallAsync(SelectedHall.HallId);
                    Halls.Remove(SelectedHall);
                    SelectedHall = null;

                    MessageBox.Show("Зал успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении зала: {ex.Message}", "Ошибка",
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