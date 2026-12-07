using System;
using System.Linq;
using System.Windows;

namespace csharp_DBCourseWork_sem5.Services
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
        }
    }
}