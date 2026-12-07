using System.Windows;
using csharp_DBCourseWork_sem5.Services;
using csharp_DBCourseWork_sem5.ViewModels;

namespace csharp_DBCourseWork_sem5.Views
{
    public partial class AnalyticsWindow : Window
    {
        private readonly AnalyticsViewModel _vm;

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

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;
            await _vm.InitializeCommand.ExecuteAsync(null);
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            ThemeService.ThemeChanged -= OnThemeChanged;
            Closed -= OnClosed;
        }

        private void OnThemeChanged()
        {
            if (Dispatcher.CheckAccess())
                _vm.RefreshPlots();
            else
                Dispatcher.Invoke(_vm.RefreshPlots);
        }
    }
}