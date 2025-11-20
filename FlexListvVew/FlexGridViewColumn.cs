using System.Windows;
using System.Windows.Controls;

namespace FineControls
{
   /// <summary>
   /// Расширение GridViewColumn с поддержкой пропорциональной ширины через GridLength.
   /// Позволяет использовать "*" для автоматического заполнения доступного пространства.
   /// </summary>
   /// <example>
   /// <code>
   /// &lt;GridView&gt;
   ///    &lt;GridViewColumn Header="ID" Width="60"/&gt;
   ///    &lt;local:FlexGridViewColumn Header="Name" Width="150"/&gt;
   ///    &lt;local:FlexGridViewColumn Header="Description" Width="*"/&gt;
   ///    &lt;local:FlexGridViewColumn Header="Tags" Width="2*"/&gt;
   /// &lt;/GridView&gt;
   /// </code>
   /// </example>
   public class FlexGridViewColumn : GridViewColumn
   {
      /// <summary>
      /// Dependency Property для ширины колонки в формате GridLength.
      /// Поддерживает абсолютные значения (150), авто (*) и пропорции (2*).
      /// </summary>
      new public static readonly DependencyProperty WidthProperty =
          DependencyProperty.Register(
              "Width",  // Регистрируем как "Width" чтобы работало в XAML
              typeof(GridLength),
              typeof(FlexGridViewColumn),
              new PropertyMetadata(new GridLength(10, GridUnitType.Pixel),OnFlexWidthChanged));

      public static readonly DependencyProperty MinWidthProperty =
          DependencyProperty.Register(
              "MinWidth",
              typeof(double),
              typeof(FlexGridViewColumn),
              new PropertyMetadata(10.0,OnFlexMinWidthChanged));

      public static readonly DependencyProperty MaxWidthProperty =
          DependencyProperty.Register(
              "MaxWidth",
              typeof(double),
              typeof(FlexGridViewColumn),
              new PropertyMetadata(double.NaN,OnFlexMaxWidthChanged));

      /// <summary>
      /// Ширина колонки в формате GridLength.
      /// Абсолютное значение (150) или пропорциональное (*, 2*).
      /// </summary>
      new public GridLength Width
      {
         get => (GridLength)GetValue(WidthProperty);
         set => SetValue(WidthProperty, value);
      }

      public double MinWidth
      {
         get => (double)GetValue(MinWidthProperty);
         set => SetValue(MinWidthProperty, value);
      }
      public double MaxWidth
      {
         get => (double)GetValue(MaxWidthProperty);
         set => SetValue(MaxWidthProperty, value);
      }

      private static void OnFlexWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is FlexGridViewColumn column)
         {
            var gridLength = (GridLength)e.NewValue;

            // Синхронизируем с базовым Width для совместимости
            // Если абсолютное значение - устанавливаем сразу
            // Если Star - устанавливаем NaN как маркер для FlexListView
            if (gridLength.IsAbsolute)
            {
               ((GridViewColumn)column).Width = gridLength.Value;
            }
            else
            {
               // Star колонка - FlexListView установит реальное значение позже
               ((GridViewColumn)column).Width = double.NaN;
            }
         }
      }
      private static void OnFlexMaxWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is FlexGridViewColumn column)
         {
            column.MaxWidth = (double)e.NewValue;
         }
      }
      private static void OnFlexMinWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is FlexGridViewColumn column)
         {
            column.MinWidth = (double)e.NewValue;
         }
      }
   }
}
