using System;
using System.Globalization;
using System.Windows;

namespace FineControls.Converters
{
    /// <summary>
    /// Конвертирует Boolean в Visibility
    /// True -> Visible, False -> Collapsed (или Hidden)
    /// </summary>
    public class BooleanToVisibilityConverter : ConverterBase
    {
        /// <summary>
        /// Инвертировать логику (True -> Collapsed, False -> Visible)
        /// </summary>
        public bool Invert { get; set; } = false;

        /// <summary>
        /// Использовать Hidden вместо Collapsed для невидимого состояния
        /// </summary>
        public bool UseHidden { get; set; } = false;

        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not bool boolValue)
                return Visibility.Collapsed;

            // Применяем инверсию, если нужно
            if (Invert)
                boolValue = !boolValue;

            if (boolValue)
                return Visibility.Visible;

            return UseHidden ? Visibility.Hidden : Visibility.Collapsed;
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not Visibility visibility)
                return false;

            bool result = visibility == Visibility.Visible;

            // Применяем инверсию при обратной конвертации
            if (Invert)
                result = !result;

            return result;
        }
    }

    /// <summary>
    /// Сокращенный вариант: Инвертированный BooleanToVisibilityConverter
    /// True -> Collapsed, False -> Visible
    /// </summary>
    public class InvertedBooleanToVisibilityConverter : BooleanToVisibilityConverter
    {
        public InvertedBooleanToVisibilityConverter()
        {
            Invert = true;
        }
    }
}
