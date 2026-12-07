using System.Globalization;
using System.Windows.Data;

namespace csharp_DBCourseWork_sem5.Converters
{
    public sealed class HotkeyActionNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value?.ToString() switch
            {
                "Run" => "Выполнить запрос",
                "Export" => "Экспорт в Excel",
                "Search" => "Поиск",
                "Save" => "Сохранить изменения",
                _ => value ?? ""
            };

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}