using CinemaManagementApp.Repositories;
using System.Windows.Input;
using System.Windows;
using Firebase.Auth;
using CommunityToolkit.Mvvm.Input;
using CinemaManagementApp.Views;
using System.ComponentModel;

namespace CinemaControlSystem.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly UserRepository _userRepository;

        private string _email;
        private string _password;

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public ICommand LoginCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public LoginViewModel()
        {
            _userRepository = new UserRepository();
            LoginCommand = new RelayCommand(Login);
            Email = "admin@cinema.com";
            Password = "admin123";
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private async void Login()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            try
            {
                var auth = await _userRepository.LoginAsync(Email, Password);
                if (auth != null)
                {
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    Application.Current.MainWindow?.Close();
                }
            }
            catch (FirebaseAuthException ex)
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message);
            }
        }
    }
}