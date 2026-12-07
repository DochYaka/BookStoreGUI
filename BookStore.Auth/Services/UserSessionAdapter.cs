using BookStore.Auth.Models.Interfaces;
using BookStore.Auth.Sevices;

namespace BookStore.Auth.Services
{
    public class UserSessionAdapter : IUserSession
    {
        private User? _currentUser;

        public User? CurrentUser => _currentUser;

        public string Login => _currentUser?.Login ?? string.Empty;

        public string CurrentRole => _currentUser?.Role ?? string.Empty;

        public void SetUser(User user) => _currentUser = user;

        public void Clear() => _currentUser = null;
    }
}
