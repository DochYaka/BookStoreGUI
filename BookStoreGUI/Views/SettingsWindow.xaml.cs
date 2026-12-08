using BookStoreGUI.Models;
using BookStoreGUI.Services;
using BookStoreGUI.Services.Themes;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookStoreGUI
{
    public partial class SettingsWindow : Window
    {
        private readonly ObservableCollection<HotkeySetting> _hotkeys;
        private readonly bool _themeWasChanged;
        private readonly bool _densityWasChanged;
        private readonly bool _initialDark;
        private readonly bool _initialCompact;

        /// <summary>
        /// Загружает настройки приложения и подготавливает элементы управления окна настроек.
        /// </summary>
        /// <summary>
        /// Загружает текущие настройки и заполняет элементы управления окна.
        /// </summary>
        public SettingsWindow()
        {
            InitializeComponent();

            var s = AppSettings.Load();
            _initialDark = s.IsDarkTheme;
            _initialCompact = s.IsCompact;

            chkDarkTheme.IsChecked = s.IsDarkTheme;
            chkCompact.IsChecked = s.IsCompact;

            _hotkeys = new ObservableCollection<HotkeySetting>(
                s.Hotkeys.Select(h => new HotkeySetting { Action = h.Action, Gesture = h.Gesture }));
            icHotkeys.ItemsSource = _hotkeys;

            _themeWasChanged = false;
            _densityWasChanged = false;
        }

        // === Захват комбинации ===
        /// <summary>
        /// Записывает нажатое сочетание клавиш в поле настройки горячей клавиши.
        /// </summary>
        private void HotkeyTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not TextBox tb) return;
            if (tb.DataContext is not HotkeySetting setting) return;

            var key = e.Key == Key.System ? e.SystemKey : e.Key;

            // Одиночные модификаторы игнорируем — ждём «настоящую» клавишу
            if (key is Key.LeftCtrl or Key.RightCtrl
                     or Key.LeftShift or Key.RightShift
                     or Key.LeftAlt or Key.RightAlt
                     or Key.LWin or Key.RWin)
            {
                e.Handled = true;
                return;
            }

            if (key == Key.Escape)
            {
                setting.Gesture = "";
                tb.Text = "";
                e.Handled = true;
                return;
            }

            var gesture = new KeyGesture(key, Keyboard.Modifiers);
            setting.Gesture = gesture.GetDisplayStringForCulture(
                System.Globalization.CultureInfo.CurrentUICulture);
            tb.Text = setting.Gesture;

            e.Handled = true;
        }

        /// <summary>
        /// Выделяет весь текст поля горячей клавиши при получении фокуса.
        /// </summary>
        private void HotkeyTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb)
                tb.SelectAll();
        }

        /// <summary>
        /// Очищает назначенное сочетание клавиш.
        /// </summary>
        private void ClearHotkey_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: HotkeySetting s })
                s.Gesture = "";
        }

        /// <summary>
        /// Восстанавливает список горячих клавиш по умолчанию.
        /// </summary>
        private void ResetHotkeys_Click(object sender, RoutedEventArgs e)
        {
            _hotkeys.Clear();
            foreach (var h in AppSettings.DefaultHotkeys())
                _hotkeys.Add(h);
        }

        // === Сохранение ===
        /// <summary>
        /// Проверяет и сохраняет настройки, а затем применяет изменения темы и плотности интерфейса.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var errors = ValidateHotkeys(_hotkeys);
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Проверьте горячие клавиши",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var s = AppSettings.Load();
            s.IsDarkTheme = chkDarkTheme.IsChecked == true;
            s.IsCompact = chkCompact.IsChecked == true;
            s.Hotkeys = _hotkeys
                .Where(h => !string.IsNullOrWhiteSpace(h.Gesture) || !string.IsNullOrWhiteSpace(h.Action))
                .Select(h => new HotkeySetting { Action = h.Action, Gesture = h.Gesture })
                .ToList();
            s.Save();

            if (s.IsDarkTheme != _initialDark)
                ThemeService.ChangeTheme(s.IsDarkTheme);

            if (s.IsCompact != _initialCompact)
                ThemeService.SetDensity(s.IsCompact);

            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Отменяет изменения настроек и закрывает окно.
        /// </summary>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        /// <summary>
        /// Проверяет горячие клавиши на дублирование и запрещённое сочетание Alt+F4.
        /// </summary>
        private static List<string> ValidateHotkeys(IEnumerable<HotkeySetting> hotkeys)
        {
            var errors = new List<string>();
            var used = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var h in hotkeys)
            {
                if (string.IsNullOrWhiteSpace(h.Gesture)) continue;

                if (used.TryGetValue(h.Gesture, out var other))
                    errors.Add($"«{h.Gesture}» назначена и на «{other}», и на «{h.Action}».");
                else
                    used[h.Gesture] = h.Action;

                if (h.Gesture.Equals("Alt+F4", StringComparison.OrdinalIgnoreCase))
                    errors.Add("Alt+F4 зарезервирована системой.");
            }
            return errors;
        }
    }
}
