using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FineControls.Converters
{

    /// <summary>
    /// Сравнивает значение с параметром и возвращает Visibility
    /// Равно -> Visible, Не равно -> Collapsed
    /// </summary>
    /// <example>
    /// <code>
    /// <!-- Показать только для конкретного значения enum -->;
    /// <TextBlock Text="Обрабатывается..." 
    ///            Visibility="{Binding Status, 
    ///            Converter={local:EqualityToVisibilityConverter}, 
    ///            ConverterParameter={x:Static local:OrderStatus.Processing}}"/>;
    /// 
    /// <!-- Показать для всех, кроме конкретного значения (инверсия) -->;
    /// <Button Content="Отменить" 
    ///         Visibility="{Binding Status, 
    ///         Converter={local:EqualityToVisibilityConverter Invert=True}, 
    ///         ConverterParameter={x:Static local:OrderStatus.Completed}}"/>;
    /// </code>
    /// </example>
    public class EqualityToVisibilityConverter : ConverterBase
    {
        /// <summary>
        /// Инвертировать результат (не равно -> Visible)
        /// </summary>
        public bool Invert { get; set; } = false;

        /// <summary>
        /// Использовать Hidden вместо Collapsed
        /// </summary>
        public bool UseHidden { get; set; } = false;

        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isEqual = Equals(value, parameter);

            // Применяем инверсию
            bool shouldBeVisible = Invert ? !isEqual : isEqual;

            if (shouldBeVisible)
                return Visibility.Visible;

            return UseHidden ? Visibility.Hidden : Visibility.Collapsed;
        }
    }
}
