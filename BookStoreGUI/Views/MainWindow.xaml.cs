using BookStoreGUI.Models;
using BookStoreGUI.Models.Entities;
using BookStoreGUI.Services;
using BookStoreGUI.Services.Tables;
using BookStoreGUI.Services.Themes;
using BookStoreGUI.ViewModels;
using BookStoreGUI.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Threading;

namespace BookStoreGUI
{
    public partial class MainWindow : Window
    {
        private readonly IPageService _pages;
        private readonly INavigationService _navigation;
        private AnalyticsWindow? _analyticsWindow;
        private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };

        public MainWindow(MainViewModel vm, INavigationService navigation, IPageService pages)
        {
            InitializeComponent();

            _pages = pages;
            _navigation = navigation;

            DataContext = vm;

            UpdateClock();
            _clockTimer.Tick += (_, _) => UpdateClock();
            Loaded += (_, _) => _clockTimer.Start();
            Closed += (_, _) => _clockTimer.Stop();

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

        private void UpdateClock()
        {
            if (CurrentTimeText != null)
                CurrentTimeText.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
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
            if (DataContext is not MainViewModel vm || !vm.IsEditMode)
            {
                e.Cancel = true;
                return;
            }

            if (e.Column is DataGridBoundColumn column
                && column.Binding is System.Windows.Data.Binding binding
                && vm.IsKeyColumn(binding.Path.Path))
            {
                e.Cancel = true;
            }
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

        private void OpenRequest_Click(object sender, RoutedEventArgs e)
        {
            rtbRawSql.Document = new FlowDocument(new Paragraph());
            if (DataContext is MainViewModel vm)
            {
                vm.RawSql = string.Empty;
                vm.IsSqlEditorVisible = true;
            }
            rtbRawSql.Focus();
        }

        private void InputRequestAuthors_Click(object sender, RoutedEventArgs e)
        {
            string queries = "SELECT a.first_name, a.last_name, a.middle_name, COUNT(*) AS Количество \r\n" +
                "FROM author a\r\n" +
                "JOIN author_book ab ON a.id = ab.author_id\r\n" +
                "JOIN book b ON b.id = ab.book_id\r\n" +
                "GROUP BY (a.first_name, a.last_name, a.middle_name)\r\nORDER BY Количество DESC;";

            rtbRawSql.Document = new FlowDocument(new Paragraph(new Run(queries)));
            if (DataContext is MainViewModel vm)
                vm.IsSqlEditorVisible = true;
        }

        private void InputRequestAvgPrice_Click(object sender, RoutedEventArgs e)
        {
            string queries = "SELECT AVG(o.quantity * c.sale_price) AS Ср_Сумма\r\n" +
                "FROM orders o\r\n" +
                "JOIN copy c ON o.copy_id = c.id;";

            rtbRawSql.Document = new FlowDocument(new Paragraph(new Run(queries)));
            if (DataContext is MainViewModel vm)
                vm.IsSqlEditorVisible = true;
        }

        private void InputRequestWomans_Click(object sender, RoutedEventArgs e)
        {
            string queries = "SELECT *\r\n" +
                "FROM author a\r\n" +
                "WHERE a.middle_name LIKE '%а' OR a.middle_name LIKE '%я';";

            rtbRawSql.Document = new FlowDocument(new Paragraph(new Run(queries)));
            if (DataContext is MainViewModel vm)
                vm.IsSqlEditorVisible = true;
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