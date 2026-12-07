using BookStore.Auth.Sevices;

namespace BookStore.Auth.Models.Interfaces
{
    public interface IUsersRepository
    {
        Task<User?> GetUserByLoginAsync(string login);
        Task SaveUserAsync(User user);
    }
}
