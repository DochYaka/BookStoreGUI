using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace csharp_DBCourseWork_sem5.Services
{
    /// <summary>Цвета для OxyPlot, резолвятся из текущей темы WPF.</summary>
    public readonly record struct PlotColors(
        OxyColor Text,           // подписи, заголовки, легенда
        OxyColor Grid,           // сетка
        OxyColor Axis,           // линии осей
        OxyColor PlotBorder,     // рамка области графика
        OxyColor Background,     // фон графика
        OxyColor Series);        // линия/столбцы

    public static class AnalyticsPlotBuilder
    {
        public static PlotModel BuildLine(
            string title,
            IReadOnlyList<string> labels,
            IReadOnlyList<double> values,
            string xTitle = "",
            string yTitle = "",
            string seriesTitle = "",
            PlotColors? colors = null)
        {
            var c = colors ?? DefaultDark();

            var model = new PlotModel
            {
                Title = title,
                TitleColor = c.Text,
                TextColor = c.Text,
                PlotAreaBorderColor = c.PlotBorder,
                Background = c.Background,
            };

            var series = new LineSeries
            {
                Title = seriesTitle,
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                Color = c.Series,
                MarkerFill = c.Series,
                StrokeThickness = 2,
            };

            for (int i = 0; i < values.Count; i++)
                series.Points.Add(new DataPoint(i, values[i]));

            model.Series.Add(series);

            model.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                ItemsSource = labels.ToList(),
                Title = xTitle,
                TitleColor = c.Text,
                TextColor = c.Text,
                TicklineColor = c.Axis,
                AxislineColor = c.Axis,
                MajorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = c.Grid,
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = yTitle,
                TitleColor = c.Text,
                TextColor = c.Text,
                TicklineColor = c.Axis,
                AxislineColor = c.Axis,
                MinimumPadding = 0,
                AbsoluteMinimum = 0,
                MajorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = c.Grid,
                LabelFormatter = v => v.ToString("N0"),
            });

            return model;
        }

        public static PlotModel BuildBar(
            string title,
            IReadOnlyList<string> labels,
            IReadOnlyList<double> values,
            string xTitle = "",
            string yTitle = "",
            PlotColors? colors = null)
        {
            var c = colors ?? DefaultDark();

            var model = new PlotModel
            {
                Title = title,
                TitleColor = c.Text,
                TextColor = c.Text,
                PlotAreaBorderColor = c.PlotBorder,
                Background = c.Background,
            };

            var series = new BarSeries
            {
                FillColor = c.Series,
                StrokeThickness = 0,
            };

            for (int i = 0; i < values.Count; i++)
                series.Items.Add(new BarItem(values[i]));

            model.Series.Add(series);

            model.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Left,
                ItemsSource = labels.ToList(),
                Title = yTitle,
                TitleColor = c.Text,
                TextColor = c.Text,
                TicklineColor = c.Axis,
                AxislineColor = c.Axis,
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = xTitle,
                TitleColor = c.Text,
                TextColor = c.Text,
                TicklineColor = c.Axis,
                AxislineColor = c.Axis,
                MinimumPadding = 0,
                AbsoluteMinimum = 0,
                LabelFormatter = v => v.ToString("N0"),
            });

            return model;
        }

        private static PlotColors DefaultDark() => new(
            Text: OxyColors.White,
            Grid: OxyColor.Parse("#33FFFFFF"),
            Axis: OxyColors.Gray,
            PlotBorder: OxyColors.Gray,
            Background: OxyColors.Transparent,
            Series: OxyColor.Parse("#4FC3F7"));
    }
}