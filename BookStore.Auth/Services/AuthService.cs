using BookStore.Auth.Models.Interfaces;
using BookStore.Auth.Models;

namespace BookStore.Auth.Sevices
{
    public class AuthService : IAuthService
    {
        private readonly IUsersRepository _users;
        private readonly IUserSession _session;

        public AuthService(IUsersRepository users, IUserSession session)
        {
            _users = users;
            _session = session;
        }

        public async Task<AuthResult> TryLogin(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return AuthResult.Fail(AuthErrorKind.InvalidCredentials, "Введите логин и пароль.");

            try
            {
                var user = await _users.GetUserByLoginAsync(login);
                if (user == null)
                    return AuthResult.Fail(AuthErrorKind.InvalidCredentials, "Пользователь не найден.");

                if (!PasswordHasher.Verify(password, user.PasswordHash, user.Salt))
                    return AuthResult.Fail(AuthErrorKind.InvalidCredentials, "Неверный пароль.");

                _session.SetUser(user);
                return AuthResult.Ok(user);
            }
            catch (DatabaseUnavailableException ex)
            {
                return AuthResult.Fail(AuthErrorKind.DatabaseUnavailable, ex.Message);
            }
            catch (Exception ex)
            {
                return AuthResult.Fail(AuthErrorKind.Unknown, ex.Message);
            }
        }
    }
}
