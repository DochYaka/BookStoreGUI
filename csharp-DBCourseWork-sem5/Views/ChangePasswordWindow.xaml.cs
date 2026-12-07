using csharp_DBCourseWork_sem5.ViewModels;
using System.Windows;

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
                MessageBox.Show("Пароль успешно изменен! Теперь вы можете войти с новым паролем.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            };
        }

        private void Pwd_Changed(object sender, RoutedEventArgs e)
        {
            _vm.OldPassword = txtOldPassword.Password;
            _vm.NewPassword = txtNewPassword.Password;
            _vm.ConfirmPassword = txtConfirmPassword.Password;
        }
    }
}