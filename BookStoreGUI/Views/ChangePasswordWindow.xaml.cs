using BookStore.Auth.Models.Interfaces;
using BookStoreGUI.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BookStoreGUI
{
    public partial class ChangePasswordWindow : Window
    {
        private readonly ChangePasswordViewModel _vm;

        /// <summary>
        /// Инициализирует окно смены пароля и подписывается на события модели представления.
        /// </summary>
        /// <summary>
        /// Инициализирует окно смены пароля и подписывается на события модели представления.
        /// </summary>
        public ChangePasswordWindow(ChangePasswordViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;

            vm.ErrorOccurred += (_, msg) =>
                MessageBox.Show(msg, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

            vm.Succeeded += (_, _) =>
            {
                MessageBox.Show("Пароль успешно изменён! Теперь вы можете войти с новым паролем.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            };
        }

        /// <summary>
        /// Синхронизирует пароль с моделью представления и видимым полем пароля.
        /// </summary>
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is not ChangePasswordViewModel vm) return;
            vm.OldPassword = txtOldPassword.Password;
            vm.NewPassword = txtNewPassword.Password;
            vm.ConfirmPassword = txtConfirmPassword.Password;
        }
    }
}
