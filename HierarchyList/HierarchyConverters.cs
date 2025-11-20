using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FineControls.Converters
{
   /// <summary>
   /// Сравнивает два объекта на равенство.
   /// Используется для определения выбранного элемента в HierarchyList.
   /// </summary>
   public class IsEqualConverter : IMultiValueConverter
   {
      public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
      {
         if (values.Length >= 2)
         {
            return Equals(values[0], values[1]);
         }
         return false;
      }

      public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
      {
         throw new NotImplementedException();
      }
   }

   /// <summary>
   /// Конвертирует уровень вложенности и размер отступа в Margin.
   /// Используется для создания визуальных отступов в иерархическом списке.
   /// </summary>
   public class LevelIndentToMarginConverter : IMultiValueConverter
   {
      public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
      {
         if (values.Length >= 2 &&
             values[0] is int level &&
             values[1] is double indentSize)
         {
            double leftMargin = level * indentSize;
            return new Thickness(leftMargin, 0, 0, 0);
         }

         return new Thickness(0);
      }

      public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
      {
         throw new NotImplementedException();
      }
   }


}
