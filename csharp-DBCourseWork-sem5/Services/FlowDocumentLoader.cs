using System.IO;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows;

namespace csharp_DBCourseWork_sem5.Services
{
    internal static class FlowDocumentLoader
    {
        public static FlowDocument Load(string relativePath)
        {
            var path = Path.Combine(AppContext.BaseDirectory, relativePath);

            if (!File.Exists(path))
                return Error($"Файл справки не найден:\n{path}");

            try
            {
                using var stream = File.OpenRead(path);
                return XamlReader.Load(stream) as FlowDocument
                       ?? Error("Не удалось прочитать содержимое (ожидался FlowDocument).");
            }
            catch (Exception ex)
            {
                return Error($"Не удалось загрузить справку:\n{ex.Message}");
            }
        }

        private static FlowDocument Error(string message)
        {
            var doc = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 14,
                PagePadding = new Thickness(20)
            };
            doc.Blocks.Add(new Paragraph(new Run(message))
            {
                Foreground = Brushes.DarkRed
            });
            return doc;
        }
    }
}