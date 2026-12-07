using BookStore.Auth.Models.Interfaces;
using csharp_DBCourseWork_sem5.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace csharp_DBCourseWork_sem5
{
    public partial class ChangePasswordWindow : Window
    {
        private readonly ChangePasswordViewModel _vm;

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

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is not ChangePasswordViewModel vm) return;
            vm.OldPassword = txtOldPassword.Password;
            vm.NewPassword = txtNewPassword.Password;
            vm.ConfirmPassword = txtConfirmPassword.Password;
        }
    }
}