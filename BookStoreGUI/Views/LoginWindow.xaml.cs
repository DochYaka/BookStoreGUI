using BookStoreGUI.Services;
using BookStoreGUI.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BookStoreGUI
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly INavigationService _navigation;
        private readonly IPageService _pages;

        /// <summary>
        /// Инициализирует окно авторизации и подписывается на события результата входа.
        /// </summary>
        /// <summary>
        /// Инициализирует окно авторизации и подписывается на события результата входа.
        /// </summary>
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


        /// <summary>
        /// Открывает главное окно после успешной авторизации и закрывает окно входа.
        /// </summary>
        private void OnLoginSucceeded(object? sender, System.EventArgs e)
        {
            _navigation.ShowMain();
            Close();
        }

        /// <summary>
        /// Показывает сообщение о недоступности базы данных.
        /// </summary>
        private void OnDbConnectFailed(object? sender, System.EventArgs e)
            => MessageBox.Show("База данных недоступна. Проверьте подключение к серверу и повторите попытку.");

        /// <summary>
        /// Показывает сообщение о неизвестной ошибке авторизации.
        /// </summary>
        private void OnUnknownError(object? sender, System.EventArgs e)
            => MessageBox.Show("Неизвестная ошибка");

        /// <summary>
        /// Показывает сообщение о неверном логине или пароле.
        /// </summary>
        private void OnLoginFailed(object? sender, System.EventArgs e)
            => MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

        /// <summary>
        /// Синхронизирует пароль с моделью представления и видимым полем пароля.
        /// </summary>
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

        /// <summary>
        /// Открывает окно настроек.
        /// </summary>
        private void OpenSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow();
            settingsWindow.ShowDialog();
        }

        private bool _syncing;

        /// <summary>
        /// Синхронизирует видимый текст пароля со скрытым полем пароля.
        /// </summary>
        private void PasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_syncing || passwordVisible.Visibility != Visibility.Visible) 
                return;

            _syncing = true;
            passwordBox.Password = passwordVisible.Text;
            _syncing = false;
        }

        /// <summary>
        /// Подсветка кнопки показа пароля при наведении мыши.
        /// </summary>
        private void toggleShow_MouseEnter(object sender, MouseEventArgs e)
        {
            toggleShow.Background = new SolidColorBrush(Color.FromArgb(0xB0, 0xFF, 0xFF, 0xFF));
        }

        /// <summary>
        /// Возврат исходного цвета кнопки показа пароля.
        /// </summary>
        private void toggleShow_MouseLeave(object sender, MouseEventArgs e)
        {
            toggleShow.Background = new SolidColorBrush(Color.FromArgb(0x80, 0xFF, 0xFF, 0xFF));
        }

        /// <summary>
        /// Показывает пароль и переключает значок на открытый глаз.
        /// </summary>
        private void ToggleShow_Checked(object sender, RoutedEventArgs e)
        {
            passwordVisible.Text = passwordBox.Password;
            passwordVisible.Visibility = Visibility.Visible;
            passwordBox.Visibility = Visibility.Collapsed;
            eyeIcon.Source = new BitmapImage(new Uri("/Images/akar-icons--eye-open.png", UriKind.Relative));
        }

        /// <summary>
        /// Скрывает пароль и переключает значок на закрытый глаз.
        /// </summary>
        private void ToggleShow_Unchecked(object sender, RoutedEventArgs e)
        {
            passwordBox.Password = passwordVisible.Text;
            passwordBox.Visibility = Visibility.Visible;
            passwordVisible.Visibility = Visibility.Collapsed;
            eyeIcon.Source = new BitmapImage(new Uri("/Images/akar-icons--eye-closed.png", UriKind.Relative));
        }
    }
}
