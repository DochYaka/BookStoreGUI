using BookStoreGUI.Services;
using BookStoreGUI.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BookStoreGUI
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly INavigationService _navigation;
        private readonly IPageService _pages;

        public LoginWindow(LoginViewModel vm, INavigationService navigation, IPageService pages)
        {
            InitializeComponent();

            _navigation = navigation;
            _pages = pages;
            DataContext = vm;

            vm.LoginSucceeded += OnLoginSucceeded;
            vm.LoginFailed += OnLoginFailed;
            vm.DbConnectFailed += OnDbConnectFailed;
            vm.UnknownError += OnUnknownError;

            fmPage.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Открыть страницу
        /// </summary>
        private void OpenPage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem item) return;
            if (item.Header is not string name) return;

            fmPage.Visibility = Visibility.Visible;

            _pages.Open(name, fmPage);
        }


        private void OnLoginSucceeded(object? sender, System.EventArgs e)
        {
            _navigation.ShowMain();
            Close();
        }

        private void OnDbConnectFailed(object? sender, System.EventArgs e)
            => MessageBox.Show("База данных недоступна. Проверьте подключение к серверу и повторите попытку.");

        private void OnUnknownError(object? sender, System.EventArgs e)
            => MessageBox.Show("Неизвестная ошибка");

        private void OnLoginFailed(object? sender, System.EventArgs e)
            => MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = ((PasswordBox)sender).Password;

            if (_syncing || passwordVisible.Visibility != Visibility.Visible) return;
            _syncing = true;
            passwordVisible.Text = passwordBox.Password;
            _syncing = false;
        }

        /// <summary>
        /// Смена цвета для Border
        /// </summary>
        private void brdLogin_MouseEnter(object sender, MouseEventArgs e)
        {
            brdLogin.Background = new SolidColorBrush(Color.FromArgb(0xB0, 0xFF, 0xFF, 0xFF));
        }

        /// <summary>
        /// Смена цвета для Border
        /// </summary>
        private void brdLogin_MouseLeave(object sender, MouseEventArgs e)
        {
            brdLogin.Background = new SolidColorBrush(Color.FromArgb(0x80, 0xFF, 0xFF, 0xFF));
        }

        /// <summary>
        /// Закрыть страницу/окно
        /// </summary>
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            if (fmPage.Content == null)
            {
                Application.Current.Shutdown();
                return;
            }

            if (fmPage.Content != null)
            {
                fmPage.Content = null;
                fmPage.Visibility = Visibility.Collapsed;
            }
        }

        private void OpenSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow();
            settingsWindow.ShowDialog();
        }

        private bool _syncing;

        private void PasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_syncing || passwordVisible.Visibility != Visibility.Visible) 
                return;

            _syncing = true;
            passwordBox.Password = passwordVisible.Text;
            _syncing = false;
        }

        private void ToggleShow_Checked(object sender, RoutedEventArgs e)
        {
            passwordVisible.Text = passwordBox.Password;
            passwordVisible.Visibility = Visibility.Visible;
            passwordBox.Visibility = Visibility.Collapsed;
        }

        private void ToggleShow_Unchecked(object sender, RoutedEventArgs e)
        {
            passwordBox.Password = passwordVisible.Text;
            passwordBox.Visibility = Visibility.Visible;
            passwordVisible.Visibility = Visibility.Collapsed;
        }
    }
}