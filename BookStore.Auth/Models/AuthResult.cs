using BookStore.Auth.Sevices;

namespace BookStore.Auth.Models
{
    public enum AuthErrorKind
    {
        None,
        InvalidCredentials,
        DatabaseUnavailable,
        Unknown
    }

    public class AuthResult
    {
        public bool Success { get; init; }
        public string? Error { get; init; }
        public AuthErrorKind ErrorKind { get; init; } = AuthErrorKind.None;
        public User? User { get; init; }

        public static AuthResult Ok(User user)
            => new() { Success = true, User = user };

        public static AuthResult Fail(AuthErrorKind kind, string error)
            => new() { Success = false, ErrorKind = kind, Error = error };
    }
}
