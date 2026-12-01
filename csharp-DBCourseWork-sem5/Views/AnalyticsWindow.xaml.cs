using csharp_DBCourseWork_sem5.ViewModels;
using System.Windows;

namespace csharp_DBCourseWork_sem5.Views
{
    public partial class AnalyticsWindow : Window
    {
        private bool _initialized;

        public AnalyticsWindow(AnalyticsViewModel vm)
        {
            InitializeComponent();

            DataContext = vm;

            Loaded += (_, _) =>
            {
                if (_initialized) return;
                _initialized = true;
                vm.InitializeCommand.Execute(null);
            };
        }
    }
}
