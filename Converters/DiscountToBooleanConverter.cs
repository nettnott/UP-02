using System;
using System.Globalization;
using System.Windows.Data;

namespace UP_02.Converters
{
    /// <summary>
    /// Конвертер для подсветки строк по скидке.
    /// </summary>
    public class DiscountToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !decimal.TryParse(value.ToString(), out decimal discount))
                return false;

            decimal threshold = 15;
            if (parameter != null && decimal.TryParse(parameter.ToString(), out decimal paramValue))
                threshold = paramValue;

            return discount > threshold;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}