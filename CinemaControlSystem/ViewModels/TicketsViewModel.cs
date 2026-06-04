using CinemaManagementApp.Models;
using CinemaManagementApp.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CinemaManagementApp.ViewModels
{
    public class TicketsViewModel : INotifyPropertyChanged
    {
        private readonly string _sessionId;
        private readonly TicketRepository _ticketRepository;
        private readonly SessionRepository _sessionRepository;
        private readonly HallRepository _hallRepository;

        private ObservableCollection<Ticket> _tickets;
        private Ticket _selectedTicket;
        private int _maxSeats;
        private decimal _totalRevenue;

        public ObservableCollection<Ticket> Tickets
        {
            get => _tickets;
            set
            {
                _tickets = value;
                OnPropertyChanged(nameof(Tickets));
            }
        }

        public Ticket SelectedTicket
        {
            get => _selectedTicket;
            set
            {
                _selectedTicket = value;
                OnPropertyChanged(nameof(SelectedTicket));
                OnPropertyChanged(nameof(IsTicketSelected));
            }
        }

        public bool IsTicketSelected => SelectedTicket != null;

        public int MaxSeats
        {
            get => _maxSeats;
            set
            {
                _maxSeats = value;
                OnPropertyChanged(nameof(MaxSeats));
            }
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set
            {
                _totalRevenue = value;
                OnPropertyChanged(nameof(TotalRevenue));
            }
        }

        public ICommand DeleteTicketCommand { get; }
        public ICommand CalculateRevenueCommand { get; }

        public TicketsViewModel(string sessionId)
        {
            _sessionId = sessionId;
            _ticketRepository = new TicketRepository();
            _sessionRepository = new SessionRepository();
            _hallRepository = new HallRepository();

            Tickets = new ObservableCollection<Ticket>();

            DeleteTicketCommand = new RelayCommand(DeleteTicket, CanDeleteTicket);
            CalculateRevenueCommand = new RelayCommand(CalculateRevenue);

            LoadData();
        }

        private async void LoadData()
        {
            // Загрузка информации о зале
            var session = await _sessionRepository.GetSessionByIdAsync(_sessionId);
            if (session != null)
            {
                var hall = await _hallRepository.GetHallByIdAsync(session.HallId);
                if (hall != null)
                {
                    MaxSeats = hall.Seats;
                }
            }

            // Загрузка билетов
            var tickets = await _ticketRepository.GetTicketsBySessionAsync(_sessionId);
            Tickets = new ObservableCollection<Ticket>(tickets);

            // Рассчет выручки
            CalculateRevenue(null);
        }

        private bool CanDeleteTicket(object parameter) => IsTicketSelected;

        private async void DeleteTicket(object parameter)
        {
            if (SelectedTicket == null) return;

            var result = MessageBox.Show($"Удалить билет для {SelectedTicket.VisitorName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                await _ticketRepository.DeleteTicketAsync(SelectedTicket.TicketId);
                Tickets.Remove(SelectedTicket);
                CalculateRevenue(null);
            }
        }

        private void CalculateRevenue(object parameter)
        {
            TotalRevenue = Tickets.Sum(t => t.Price);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}