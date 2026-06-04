namespace CinemaManagementApp.Models
{
    public class User
    {
        public string UserId { get; set; } // Уникальный идентификатор
        public string Username { get; set; } // Логин
        public string Password { get; set; } // Пароль (хэшированный)
        public string Role { get; set; } // Роль (в данном случае "Admin")
    }
}