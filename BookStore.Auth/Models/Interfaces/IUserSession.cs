using BookStore.Auth.Sevices;

namespace BookStore.Auth.Models.Interfaces
{
    public interface IUserSession
    {
        string? Login { get; }
        string CurrentRole { get; }
        void SetUser(User user);
        void Clear();
    }
}
