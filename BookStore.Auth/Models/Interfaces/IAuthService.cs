namespace BookStore.Auth.Models.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> TryLogin(string login, string password);
    }
}
