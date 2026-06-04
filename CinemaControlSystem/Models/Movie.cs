namespace CinemaManagementApp.Models
{
    public class Movie
    {
        public string MovieId { get; set; } // Уникальный идентификатор
        public string Title { get; set; } // Название фильма
        public string Description { get; set; } // Описание
        public int Duration { get; set; } // Длительность в минутах
        public string Genre { get; set; } // Жанр
    }
}