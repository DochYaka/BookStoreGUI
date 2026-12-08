using BookStore.Auth.Models.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookStoreGUI.ViewModels
{
    public partial class ChangePasswordViewModel : ObservableObject
    {
        private readonly IChangePasswordService _service;

        [ObservableProperty] private string _login = "";
        [ObservableProperty] private string _oldPassword = "";
        [ObservableProperty] private string _newPassword = "";
        [ObservableProperty] private string _confirmPassword = "";

        [ObservableProperty] private bool _isBusy;

        public event EventHandler<string>? ErrorOccurred;
        public event EventHandler? Succeeded;

        /// <summary>
        /// Инициализирует модель представления смены пароля и сохраняет сервис смены пароля.
        /// </summary>
        public ChangePasswordViewModel(IChangePasswordService service)
            => _service = service;

        /// <summary>
        /// Проверяет состояние выполнения, запрашивает смену пароля у сервиса и сообщает об успехе или ошибке.
        /// </summary>
        [RelayCommand]
        private async Task ChangePasswordAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var result = await _service.ChangeAsync(Login, OldPassword, NewPassword, ConfirmPassword);
                if (result.Success)
                    Succeeded?.Invoke(this, EventArgs.Empty);
                else
                    ErrorOccurred?.Invoke(this, result.Error ?? "Неизвестная ошибка.");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}