namespace BookStore.Auth.Models
{
    public enum ChangePasswordErrorKind
    {
        None,
        EmptyFields,
        PasswordsMismatch,
        UserNotFound,
        WrongOldPassword,
        DatabaseUnavailable,
        Unknown
    }

    public class ChangePasswordResult
    {
        public bool Success { get; init; }
        public ChangePasswordErrorKind ErrorKind { get; init; } = ChangePasswordErrorKind.None;
        public string? Error { get; init; }

        public static ChangePasswordResult Ok() => new() { Success = true };
        public static ChangePasswordResult Fail(ChangePasswordErrorKind kind, string error)
            => new() { Success = false, ErrorKind = kind, Error = error };
    }
}