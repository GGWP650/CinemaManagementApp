using System;

namespace CinemaManagementApp.Models
{
    public class Session
    {
        public string SessionId { get; set; } // Уникальный идентификатор
        public string MovieId { get; set; } // Ссылка на фильм
        public string HallId { get; set; } // Ссылка на зал
        public DateTime DateTime { get; set; } // Дата и время сеанса
        public decimal TicketPrice { get; set; } // Цена билета
    }
}