using BookStore.Auth.Models;
using BookStore.Auth.Models.Interfaces;

namespace BookStore.Auth.Sevices
{
    public class ChangePasswordService : IChangePasswordService
    {
        private readonly IUsersRepository _users;

        public ChangePasswordService(IUsersRepository users) => _users = users;

        public async Task<ChangePasswordResult> ChangeAsync(
            string login, string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(login)
                || string.IsNullOrWhiteSpace(oldPassword)
                || string.IsNullOrWhiteSpace(newPassword))
                return ChangePasswordResult.Fail(ChangePasswordErrorKind.EmptyFields, "Заполните все поля!");


            if (newPassword != confirmPassword)
                return ChangePasswordResult.Fail(ChangePasswordErrorKind.PasswordsMismatch, "Новый пароль и подтверждение не совпадают!");

            try
            {
                var user = await _users.GetUserByLoginAsync(login);
                if (user == null)
                    return ChangePasswordResult.Fail(ChangePasswordErrorKind.UserNotFound, "Пользователь с таким логином не найден!");


                string oldHash = PasswordHasher.HashPassword(oldPassword, user.Salt);
                if (oldHash != user.PasswordHash)
                    return ChangePasswordResult.Fail(ChangePasswordErrorKind.WrongOldPassword,
                                                     "Старый пароль введен неверно!");

                string newSalt = PasswordHasher.GenerateSalt();
                user.Salt = newSalt;
                user.PasswordHash = PasswordHasher.HashPassword(newPassword, newSalt);
                await _users.SaveUserAsync(user);

                return ChangePasswordResult.Ok();
            }
            catch (DatabaseUnavailableException ex)
            {
                return ChangePasswordResult.Fail(ChangePasswordErrorKind.DatabaseUnavailable, ex.Message);
            }
            catch (Exception ex)
            {
                return ChangePasswordResult.Fail(ChangePasswordErrorKind.Unknown, ex.Message);
            }
        }
    }
}