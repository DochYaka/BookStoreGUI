using System.Windows;
using BookStoreGUI.Services;
using BookStoreGUI.ViewModels;

namespace BookStoreGUI.Views
{
    public partial class AnalyticsWindow : Window
    {
        private readonly AnalyticsViewModel _vm;

        /// <summary>
        /// Инициализирует окно аналитики, модель представления и подписки на события.
        /// </summary>
        /// <summary>
        /// Инициализирует окно аналитики, модель представления и подписки на события.
        /// </summary>
        public AnalyticsWindow(AnalyticsViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;

            Loaded += OnLoaded;
            Closed += OnClosed;

            // Подписка на смену темы (OxyPlot не понимает DynamicResource,
            // поэтому графики нужно перестраивать вручную)
            ThemeService.ThemeChanged += OnThemeChanged;
        }

        /// <summary>
        /// Запускает инициализацию данных аналитики после загрузки окна.
        /// </summary>
        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;
            await _vm.InitializeCommand.ExecuteAsync(null);
        }

        /// <summary>
        /// Отписывает окно аналитики от события изменения темы.
        /// </summary>
        private void OnClosed(object? sender, EventArgs e)
        {
            ThemeService.ThemeChanged -= OnThemeChanged;
            Closed -= OnClosed;
        }

        /// <summary>
        /// Обновляет графики аналитики в потоке интерфейса.
        /// </summary>
        private void OnThemeChanged()
        {
            if (Dispatcher.CheckAccess())
                _vm.RefreshPlots();
            else
                Dispatcher.Invoke(_vm.RefreshPlots);
        }
    }
}
