using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FineControls
{
   public static class UIHelper
   {
      #region IsVisible Attached Property

      /// <summary>
      /// Attached property для управления видимостью через Boolean
      /// true -> Visible, false -> Collapsed
      /// </summary>
      public static readonly DependencyProperty IsVisibleProperty =
          DependencyProperty.RegisterAttached(
              "IsVisible",
              typeof(bool?),
              typeof(UIHelper),
              new PropertyMetadata(null, OnIsVisibleChanged));

      public static bool? GetIsVisible(DependencyObject obj)
      {
         return (bool?)obj.GetValue(IsVisibleProperty);
      }

      public static void SetIsVisible(DependencyObject obj, bool? value)
      {
         obj.SetValue(IsVisibleProperty, value);
      }

      private static void OnIsVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UIElement element && e.NewValue is bool isVisible)
         {
            element.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
         }
      }

      #endregion

      #region IsCollapsed Attached Property

      /// <summary>
      /// Attached property для управления видимостью через Boolean (инвертированная логика)
      /// true -> Collapsed, false -> Visible
      /// </summary>
      public static readonly DependencyProperty IsCollapsedProperty =
          DependencyProperty.RegisterAttached(
              "IsCollapsed",
              typeof(bool?),
              typeof(UIHelper),
              new PropertyMetadata(null, OnIsCollapsedChanged));

      public static bool? GetIsCollapsed(DependencyObject obj)
      {
         return (bool?)obj.GetValue(IsCollapsedProperty);
      }

      public static void SetIsCollapsed(DependencyObject obj, bool? value)
      {
         obj.SetValue(IsCollapsedProperty, value);
      }

      private static void OnIsCollapsedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UIElement element && e.NewValue is bool isCollapsed)
         {
            element.Visibility = isCollapsed ? Visibility.Collapsed : Visibility.Visible;
         }
      }

      #endregion

      #region IsHidden Attached Property

      /// <summary>
      /// Attached property для управления видимостью через Boolean (Hidden вместо Collapsed)
      /// true -> Visible, false -> Hidden (элемент невидим, но занимает место)
      /// </summary>
      public static readonly DependencyProperty IsHiddenProperty =
          DependencyProperty.RegisterAttached(
              "IsHidden",
              typeof(bool?),
              typeof(UIHelper),
              new PropertyMetadata(null, OnIsHiddenChanged));

      public static bool? GetIsHidden(DependencyObject obj)
      {
         return (bool?)obj.GetValue(IsHiddenProperty);
      }

      public static void SetIsHidden(DependencyObject obj, bool? value)
      {
         obj.SetValue(IsHiddenProperty, value);
      }

      private static void OnIsHiddenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UIElement element && e.NewValue is bool isVisible)
         {
            element.Visibility = isVisible ? Visibility.Visible : Visibility.Hidden;
         }
      }

      #endregion

      #region Glyph Attached Property

      /// <summary>
      /// Attached property для установки Glyph из enum Glyphs
      /// Работает только с контролами, имеющими свойство Glyph типа string
      /// Выбрасывает исключение, если у контрола нет свойства Glyph
      /// </summary>
      /// <example>
      /// <code>
      /// <!-- Работает -->
      /// <local:TabViewItem fc:UIHelper.Glyph="Home" Title="Главная"/>
      /// <local:ActionButton fc:UIHelper.Glyph="Download" Text="Скачать"/>
      /// <local:ToolbarButton fc:UIHelper.Glyph="Settings"/>
      /// 
      /// <!-- Ошибка - нет свойства Glyph -->
      /// <Button fc:UIHelper.Glyph="Home"/> <!-- Exception! -->
      /// </code>
      /// </example>
      public static readonly DependencyProperty GlyphProperty =
          DependencyProperty.RegisterAttached(
              "Glyph",
              typeof(Glyphs?),
              typeof(UIHelper),
              new PropertyMetadata(null, OnGlyphChanged));

      public static Glyphs? GetGlyph(DependencyObject obj)
      {
         return (Glyphs?)obj.GetValue(GlyphProperty);
      }

      public static void SetGlyph(DependencyObject obj, Glyphs? value)
      {
         obj.SetValue(GlyphProperty, value);
      }

      private static void OnGlyphChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (e.NewValue == null) return;

         var glyph = (Glyphs)e.NewValue;
         var controlType = d.GetType();

         // Ищем свойство Glyph через рефлексию
         var glyphProperty = controlType.GetProperty("Glyph", BindingFlags.Public | BindingFlags.Instance);

         // Проверяем, что свойство существует и имеет правильный тип
         if (glyphProperty == null)
         {
            throw new InvalidOperationException(
                $"Control '{controlType.Name}' does not have a 'Glyph' property. " +
                $"UIHelper.Glyph can only be used with controls that have a Glyph property (e.g., TabViewItem, ActionButton, ToolbarButton).");
         }

         if (glyphProperty.PropertyType != typeof(string))
         {
            throw new InvalidOperationException(
                $"Control '{controlType.Name}' has a 'Glyph' property, but it's not of type string (found: {glyphProperty.PropertyType.Name}). " +
                $"UIHelper.Glyph requires the Glyph property to be of type string.");
         }

         if (!glyphProperty.CanWrite)
         {
            throw new InvalidOperationException(
                $"Control '{controlType.Name}' has a 'Glyph' property, but it's read-only. " +
                $"UIHelper.Glyph requires the Glyph property to be writable.");
         }

         // Получаем символ из перечисления Glyphs
         var glyphValue = glyph.ToSymbol();

         // Устанавливаем значение в свойство Glyph контрола
         glyphProperty.SetValue(d, glyphValue);
      }

      #endregion

      #region ProportionalWidthProperty

      // Attached property для указания пропорции колонки
      public static readonly DependencyProperty ProportionalWidthProperty =
          DependencyProperty.RegisterAttached(
              "ProportionalWidth",
              typeof(string),
              typeof(UIHelper),
              new PropertyMetadata(null, OnProportionalWidthChanged));

      public static void SetProportionalWidth(DependencyObject element, string value)
          => element.SetValue(ProportionalWidthProperty, value);

      public static string GetProportionalWidth(DependencyObject element)
          => (string)element.GetValue(ProportionalWidthProperty);

      private static void OnProportionalWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is GridView gridView && e.NewValue is string proportions)
         {
            var listView = FindAncestor<ListView>(gridView);
            if (listView != null)
            {
               listView.Loaded += (s, args) => UpdateColumnWidths(gridView, listView, proportions);
               listView.SizeChanged += (s, args) => UpdateColumnWidths(gridView, listView, proportions);
            }
         }
      }

      private static void UpdateColumnWidths(GridView gridView, ListView listView, string proportions)
      {
         var parts = proportions.Split(',').Select(p => p.Trim()).ToArray();

         if (parts.Length != gridView.Columns.Count)
            return;

         // Вычисляем доступную ширину
         double availableWidth = listView.ActualWidth - SystemParameters.VerticalScrollBarWidth - 5;

         // Разделяем колонки на фиксированные и пропорциональные
         var fixedWidth = 0.0;
         var starParts = new List<(int index, double proportion)>();

         for (int i = 0; i < parts.Length; i++)
         {
            if (parts[i].EndsWith("*"))
            {
               var proportion = parts[i].TrimEnd('*');
               var value = string.IsNullOrEmpty(proportion) ? 1.0 : double.Parse(proportion);
               starParts.Add((i, value));
            }
            else
            {
               var width = double.Parse(parts[i]);
               gridView.Columns[i].Width = width;
               fixedWidth += width;
            }
         }

         // Распределяем оставшуюся ширину пропорционально
         var remainingWidth = availableWidth - fixedWidth;
         var totalStars = starParts.Sum(sp => sp.proportion);

         foreach (var (index, proportion) in starParts)
         {
            var width = (remainingWidth * proportion) / totalStars;
            gridView.Columns[index].Width = width > 0 ? width : 0;
         }
      }

      private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
      {
         while (current != null)
         {
            if (current is T ancestor)
               return ancestor;
            current = VisualTreeHelper.GetParent(current);
         }
         return null;
      }
      #endregion
   }

}
