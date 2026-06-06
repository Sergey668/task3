using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace FurnaceSim.App.Converters
{
    /// <summary>
    /// Переводит долю (0..1) в длину в пикселях.
    /// Максимальная длина передаётся через ConverterParameter.
    /// </summary>
    public sealed class PercentToHeightConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double percent = value is double d ? d : 0.0;

            double max = 100.0;
            if (parameter != null)
                double.TryParse(parameter.ToString(), NumberStyles.Any,
                    CultureInfo.InvariantCulture, out max);

            if (percent < 0) percent = 0;
            if (percent > 1) percent = 1;

            return percent * max;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Переводит долю нагрева (0..1) в цвет: от холодного синего к раскалённому красному.
    /// </summary>
    public sealed class TemperatureToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double k = value is double d ? d : 0.0;
            if (k < 0) k = 0;
            if (k > 1) k = 1;

            byte r = (byte)(46 + (255 - 46) * k);
            byte g = (byte)(100 + (70 - 100) * k);
            byte b = (byte)(200 + (10 - 200) * k);

            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
