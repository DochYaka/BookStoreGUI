using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using csharp_DBCourseWork_sem5.Services;
using BookStore.Auth.Sevices;
using BookStore.Auth.Models;

namespace csharp_DBCourseWork_sem5.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        public event EventHandler? LoginSucceeded;
        public event EventHandler? LoginFailed;
        public event EventHandler? DbConnectFailed;
        public event EventHandler? UnknownError;

        [ObservableProperty]
        private string _userName = "";

        [ObservableProperty]
        private string _password = "";

        private readonly AuthService _authService;

        public LoginViewModel(AuthService authService, DatabaseWarmupService warmupService)
        {
            _authService = authService;

            _ = warmupService.WarmupAsync();
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            AuthResult res;
            try
            {
                res = await _authService.TryLogin(UserName, Password);
            }
            catch
            {
                UnknownError?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (res.Success)
            {
                LoginSucceeded?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (res.ErrorKind == AuthErrorKind.DatabaseUnavailable)
                DbConnectFailed?.Invoke(this, EventArgs.Empty);
            else if (res.ErrorKind == AuthErrorKind.InvalidCredentials)
                LoginFailed?.Invoke(this, EventArgs.Empty);
            else
                UnknownError?.Invoke(this, EventArgs.Empty);
        }
    }
}