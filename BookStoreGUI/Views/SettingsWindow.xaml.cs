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
        private readonly bool _initialDark;
        private readonly bool _initialCompact;
        private readonly double _initialFontScale;

        /// <summary>
        /// Загружает текущие настройки и заполняет элементы управления окна.
        /// </summary>
        public SettingsWindow()
        {
            InitializeComponent();

            var s = AppSettings.Load();
            _initialDark = s.IsDarkTheme;
            _initialCompact = s.IsCompact;
            _initialFontScale = s.FontScale;

            chkDarkTheme.IsChecked = s.IsDarkTheme;
            chkCompact.IsChecked = s.IsCompact;
            sldFontScale.Value = s.FontScale;

            _hotkeys = new ObservableCollection<HotkeySetting>(
                s.Hotkeys.Select(h => new HotkeySetting { Action = h.Action, Gesture = h.Gesture }));
            icHotkeys.ItemsSource = _hotkeys;
        }

        /// <summary>
        /// Живой предпросмотр масштаба шрифта.
        /// </summary>
        private void sldFontScale_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            FontScaleService.SetFontScale(e.NewValue);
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
        /// Проверяет и сохраняет настройки, а затем применяет изменения темы,
        /// плотности интерфейса и масштаба шрифта.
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
            s.FontScale = sldFontScale.Value;
            s.Hotkeys = _hotkeys
                .Where(h => !string.IsNullOrWhiteSpace(h.Gesture) || !string.IsNullOrWhiteSpace(h.Action))
                .Select(h => new HotkeySetting { Action = h.Action, Gesture = h.Gesture })
                .ToList();
            s.Save();

            if (s.IsDarkTheme != _initialDark)
                ThemeService.ChangeTheme(s.IsDarkTheme);

            if (s.IsCompact != _initialCompact)
                ThemeService.SetDensity(s.IsCompact);

            if (Math.Abs(s.FontScale - _initialFontScale) > 0.001)
                FontScaleService.SetFontScale(s.FontScale);

            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Отменяет изменения и откатывает живой предпросмотр масштаба.
        /// </summary>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            FontScaleService.SetFontScale(_initialFontScale);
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