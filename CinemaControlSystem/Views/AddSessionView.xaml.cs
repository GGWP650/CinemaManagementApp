using System.Windows;
using CinemaManagementApp.ViewModels;

namespace CinemaManagementApp.Views
{
    public partial class AddSessionView : Window
    {
        public AddSessionView()
        {
            InitializeComponent();
            DataContext = new AddSessionViewModel();
        }
    }
}