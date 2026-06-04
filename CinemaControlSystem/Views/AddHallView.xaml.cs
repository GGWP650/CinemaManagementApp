using System.Windows;
using CinemaManagementApp.ViewModels;

namespace CinemaManagementApp.Views
{
    public partial class AddHallView : Window
    {
        public AddHallView()
        {
            InitializeComponent();
            DataContext = new AddHallViewModel();
        }
    }
}