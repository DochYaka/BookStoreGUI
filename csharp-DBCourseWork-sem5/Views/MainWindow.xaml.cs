using csharp_DBCourseWork_sem5.Models;
using csharp_DBCourseWork_sem5.Services;
using csharp_DBCourseWork_sem5.Services.Tables;
using csharp_DBCourseWork_sem5.Services.Themes;
using csharp_DBCourseWork_sem5.ViewModels;
using csharp_DBCourseWork_sem5.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace csharp_DBCourseWork_sem5
{
    public partial class MainWindow : Window
    {
        private readonly IPageService _pages;
        private readonly INavigationService _navigation;
        private AnalyticsWindow? _analyticsWindow;

        public MainWindow(MainViewModel vm, INavigationService navigation, IPageService pages)
        {
            InitializeComponent();

            _pages = pages;
            _navigation = navigation;

            DataContext = vm;

            vm.LoadDataFailed += OnLoadDataFailed;
            vm.ConnectionFailed += OnConnectionFailed;

            ThemeService.ThemeChanged += OnThemeChanged;
            Closed += (_, _) => ThemeService.ThemeChanged -= OnThemeChanged;

            vm.Hotkeys.CollectionChanged += (_, _) => ApplyHotkeys(vm);
            Loaded += (_, _) => ApplyHotkeys(vm);

            vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.HighlightedRows))
                    dgData.Items.Refresh();

                if (e.PropertyName == nameof(MainViewModel.Messages))
                    tcOutput.SelectedIndex = vm.IsError ? 1 : 0;
            };

            Loaded += (_, _) => vm.Initialize();

            Closing += (_, _) => navigation.ShowLogin();
        }

        private void OnThemeChanged() => dgData.Items.Refresh();

        private void ApplyHotkeys(MainViewModel vm)
        {
            InputBindings.Clear();

            foreach (var h in vm.Hotkeys)
            {
                if (string.IsNullOrWhiteSpace(h.Gesture)) continue;

                if (!TryParseGesture(h.Gesture, out var gesture)) continue;

                ICommand? cmd = h.Action switch
                {
                    "Run" => vm.RunCommand,
                    "Export" => vm.ExportCommand,
                    "Search" => vm.SearchCommand,
                    "Save" => vm.SaveChangesCommand,
                    _ => null
                };
                if (cmd == null) continue;

                InputBindings.Add(new KeyBinding(cmd, gesture));
            }
        }

        private static bool TryParseGesture(string text, out KeyGesture gesture)
        {
            try
            {
                var converter = new KeyGestureConverter();
                gesture = (KeyGesture)converter.ConvertFromString(text)!;
                return gesture != null;
            }
            catch
            {
                gesture = null!;
                return false;
            }
        }

        private void OnLoadDataFailed(object? sender, EventArgs e)
            => MessageBox.Show($"Ошибка вывода таблиц", "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);

        private void OnConnectionFailed(object? sender, EventArgs e)
            => MessageBox.Show("Нет соединения с БД", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem { DataContext: TableInfo selectedTable } && DataContext is MainViewModel vm)
                vm.SelectedTable = selectedTable;
        }        

        private void OpenAnalytics_Click(object sender, RoutedEventArgs e)
        {
            if (_analyticsWindow != null)
            {
                _analyticsWindow.Activate();
                return;
            }

            _analyticsWindow = _navigation.ShowAnalytics();
            _analyticsWindow.Closed += AnalyticsWindow_Closed;
            AnalyticsMenuItem.IsEnabled = false;
        }

        private void AnalyticsWindow_Closed(object? sender, EventArgs e)
        {
            if (_analyticsWindow != null)
                _analyticsWindow.Closed -= AnalyticsWindow_Closed;

            _analyticsWindow = null;
            AnalyticsMenuItem.IsEnabled = true;
        }

        private void dgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
                vm.SelectedRows = dgData.SelectedItems.OfType<System.Data.DataRowView>().ToList();
        }

        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "RowError" || e.PropertyName == "HasErrors")
            {
                e.Cancel = true;
                return;
            }

            e.Column.Header = ColumnTranslator.GetDisplayName(e.PropertyName);

            e.Column.MinWidth = 20;
            e.Column.Width = DataGridLength.Auto;
            e.Column.IsReadOnly = false;
        }

        private void dgData_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(
                $"BeginningEdit: {e.Row.Item?.GetType().Name}, " +
                $"state: {(e.Row.Item as System.Data.DataRowView)?.Row.RowState}");

            if (e.Row.Item is System.Data.DataRowView rv && rv.Row.RowState is System.Data.DataRowState.Unchanged or System.Data.DataRowState.Modified)
                e.Cancel = true;
        }

        private void dgData_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (DataContext is not MainViewModel vm) return;

            if (e.Row.Item is System.Data.DataRowView rowView)
            {
                bool highlighted = vm.HighlightedRows != null
                                && vm.HighlightedRows.Length > 0
                                && vm.HighlightedRows.Contains(rowView.Row);
                e.Row.Tag = highlighted ? "highlighted" : null;
            }
            else
            {
                e.Row.Tag = null;
            }
        }

        private void OpenPage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement el) return;
            if (el.Tag is not string name || string.IsNullOrWhiteSpace(name)) return;

            fmPage.Visibility = Visibility.Visible;
            _pages.Open(name, fmPage);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            if (fmPage.Content != null)
            {
                fmPage.Content = null;
                fmPage.Visibility = Visibility.Collapsed;
            }
            else Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            dgData.CommitEdit(DataGridEditingUnit.Cell, true);
            dgData.CommitEdit(DataGridEditingUnit.Row, true);
        }

        private void rtbRawSql_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                TextRange textRange = new TextRange(rtbRawSql.Document.ContentStart, rtbRawSql.Document.ContentEnd);
                vm.RawSql = textRange.Text.Trim();
            }
        }

        private void InputRequest_Click(object sender, RoutedEventArgs e)
        {
            string queries =
                "-- 1. Книги дороже 500 рублей\n" +
                "SELECT name, year, sale_price FROM copy c\r\nJOIN book b ON c.book_id = b.id\r\n WHERE sale_price > 500 ORDER BY sale_price DESC;\n\n" +
                "-- 2. Количество книг у каждого автора\n" +
                "SELECT a.last_name, a.first_name, COUNT(ab.book_id) \r\nFROM author a \r\nLEFT JOIN author_book ab ON a.id = ab.author_id \r\nGROUP BY a.id, a.last_name, a.first_name \r\nORDER BY COUNT(ab.book_id) DESC;\r\n\n\n" +
                "-- 3. Сумма продаж по клиентам\n" +
                "SELECT p.name, COUNT(pb.book_id) \r\nFROM publisher  p\r\nLEFT JOIN publisher_book pb ON p.id = pb.publishing_house_id \r\nGROUP BY p.id, p.name \r\nORDER BY COUNT(pb.book_id) DESC;\r\n";

            rtbRawSql.Document = new FlowDocument(new Paragraph(new Run(queries)));
        }

        private void OpenSettings_Click(object sender, RoutedEventArgs e)
        {
            var win = new SettingsWindow { Owner = this };
            if (win.ShowDialog() == true && DataContext is MainViewModel vm)
            {
                vm.LoadHotkeys(AppSettings.Load().Hotkeys);
                ApplyHotkeys(vm);
            }
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            _navigation.ShowChangePassword();
        }
    }
}