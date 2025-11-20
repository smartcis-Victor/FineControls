using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace FineControls.Converters
{
    /// <summary>
    /// Базовый класс для конвертеров с поддержкой MarkupExtension
    /// Позволяет использовать конвертер без объявления в ресурсах
    /// </summary>
    public abstract class ConverterBase : MarkupExtension, IValueConverter
    {
        /// <summary>
        /// Возвращает экземпляр конвертера для использования в XAML
        /// </summary>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        /// <summary>
        /// Конвертирует значение из источника в целевое значение
        /// </summary>
        public abstract object Convert(object value, Type targetType, object parameter, CultureInfo culture);

        /// <summary>
        /// Конвертирует значение обратно из целевого в источник
        /// </summary>
        public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException($"ConvertBack не реализован для {GetType().Name}");
        }
    }
}
