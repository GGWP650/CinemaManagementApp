using Firebase.Auth;
using Firebase.Database;
using Firebase.Database.Query;
using System.Threading.Tasks;
using CinemaManagementApp.Models;

namespace CinemaManagementApp.Repositories
{
    public class UserRepository
    {
        private readonly FirebaseAuthProvider _authProvider;
        private readonly FirebaseClient _firebaseClient;

        public UserRepository()
        {
            _authProvider = new FirebaseAuthProvider(new FirebaseConfig("AIzaSyBXfWLec5czj6ET-lCTOwjGKrrZq-ZyrGY\r\n"));
            _firebaseClient = new FirebaseClient("https://cinema-268f7-default-rtdb.firebaseio.com");
        }

        // Аутентификация пользователя
        public async Task<FirebaseAuthLink> LoginAsync(string email, string password)
        {
            return await _authProvider.SignInWithEmailAndPasswordAsync(email, password);
        }

        // Регистрация пользователя
        public async Task<FirebaseAuthLink> RegisterAsync(string email, string password, string username)
        {
            var auth = await _authProvider.CreateUserWithEmailAndPasswordAsync(email, password);
            var user = new CinemaManagementApp.Models.User // Указываем полный путь к классу User
            {
                UserId = auth.User.LocalId,
                Username = username,
                Password = password, // В реальном приложении пароль должен быть хэширован
                Role = "Admin"
            };

            await _firebaseClient
                .Child("Users")
                .Child(auth.User.LocalId)
                .PutAsync(user);

            return auth;
        }
    }
}
