using BookStoreGUI.Services.Themes;
using System;
using System.Linq;
using System.Windows;

namespace BookStoreGUI.Services
{
    public static class ThemeService
    {
        public static event Action? ThemeChanged;

        public static void ChangeTheme(bool isDarkTheme)
        {
            string themePath = isDarkTheme ? "Styles/DarkTheme.xaml" : "Styles/LightTheme.xaml";

            var newTheme = new ResourceDictionary
            {
                Source = new Uri(themePath, UriKind.Relative)
            };

            var oldTheme = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.ToString().Contains("Theme.xaml"));

            if (oldTheme != null)
            {
                int index = Application.Current.Resources.MergedDictionaries.IndexOf(oldTheme);
                Application.Current.Resources.MergedDictionaries[index] = newTheme;
            }
            else
            {
                Application.Current.Resources.MergedDictionaries.Add(newTheme);
            }

            ThemeChanged?.Invoke();

            foreach (Window w in Application.Current.Windows)
                w.InvalidateVisual();

            FontScaleService.SetFontScale(AppSettings.Load().FontScale);
        }

        public static void SetDensity(bool compact)
        {
            var existing = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.ToString().Contains("Compact.xaml"));

            if (compact)
            {
                if (existing != null) return;

                var density = new ResourceDictionary
                {
                    Source = new Uri("Styles/Compact.xaml", UriKind.Relative)
                };

                Application.Current.Resources.MergedDictionaries.Add(density);
            }
            else
            {
                if (existing != null)
                    Application.Current.Resources.MergedDictionaries.Remove(existing);
            }

            foreach (Window w in Application.Current.Windows)
                w.InvalidateVisual();

            FontScaleService.SetFontScale(AppSettings.Load().FontScale);
        }
    }
}