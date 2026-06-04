using System;

namespace CinemaManagementApp.Models
{
    public class Ticket
    {
        public string TicketId { get; set; }
        public string SessionId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal Price { get; set; }
        public string VisitorName { get; set; }
        public int SeatNumber { get; set; }

        // Для отображения в UI
        public string SeatInfo => $"Место {SeatNumber}";
        public string PurchaseInfo => $"{PurchaseDate:dd.MM.yyyy HH:mm}";
        public string PriceInfo => $"{Price:0.##} BYN";
    }
}