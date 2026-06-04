using System.Windows;
using CinemaManagementApp.Views;

namespace CinemaManagementApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var loginView = new LoginView();
            loginView.Show();
        }
    }
}