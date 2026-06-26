using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SmartHome_KP.Helpers
{
    public class TemperatureToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Brushes.Black;

            double temp = System.Convert.ToDouble(value);

            if (temp < 19) return Brushes.Blue;
            if (temp < 23) return Brushes.Green;
            if (temp < 26) return Brushes.Orange;

            return Brushes.Red;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}