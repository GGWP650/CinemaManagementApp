using System.Windows;
using CinemaControlSystem.ViewModels;

namespace CinemaManagementApp.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
        }
    }
}