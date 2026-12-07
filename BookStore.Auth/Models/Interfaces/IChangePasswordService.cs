using BookStore.Auth.Models;

namespace BookStore.Auth.Models.Interfaces
{
    public interface IChangePasswordService
    {
        Task<ChangePasswordResult> ChangeAsync(string login, string oldPassword, string newPassword, string confirmPassword);
    }
}