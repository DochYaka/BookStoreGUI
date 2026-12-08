using System.Windows;

namespace BookStoreGUI.Services.Themes
{
    public static class FontScaleService
    {
        public const double Min = 0.8;
        public const double Max = 1.6;

        private static readonly Dictionary<string, double> BaseFontSizes = new()
        {
            ["FontSizeH1"] = 24,
            ["FontSizeH2"] = 18,
            ["FontSizeH3"] = 15,
            ["FontSizeBody"] = 14,
            ["FontSizeSmall"] = 12,
            ["FontSizeMono"] = 13,
        };

        private static readonly Dictionary<string, double> BaseMetrics = new()
        {
            ["ToolbarButtonSize"] = 30,
            ["MenuHeight"] = 25,
            ["DataGridRowMinHeight"] = 22,
        };

        public static event Action? FontScaleChanged;

        public static void SetFontScale(double scale)
        {
            scale = Math.Clamp(scale, Min, Max);

            var res = Application.Current?.Resources;
            if (res == null) return;

            foreach (var (key, baseSize) in BaseFontSizes)
                res[key] = Math.Round(baseSize * scale, 1);

            foreach (var (key, baseSize) in BaseMetrics)
                res[key] = Math.Round(baseSize * scale, 1);

            FontScaleChanged?.Invoke();
        }
    }
}