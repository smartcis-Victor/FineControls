using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FineControls
{
   /// <summary>
   /// Отображает иконку из Segoe MDL2 Assets.
   /// Наследуется от TextBlock для максимальной производительности и простоты.
   /// </summary>
   /// <example>
   /// <code>
   /// <!-- Простое использование -->
   /// &lt;fc:GlyphIcon Glyph="Settings"/&gt;
   /// 
   /// <!-- С настройкой размера и цвета -->
   /// &lt;fc:GlyphIcon Glyph="Home" FontSize="24" Foreground="Blue"/&gt;
   /// 
   /// <!-- В кнопке -->
   /// &lt;Button&gt;
   ///    &lt;StackPanel Orientation="Horizontal"&gt;
   ///       &lt;fc:GlyphIcon Glyph="Save" Margin="0,0,4,0"/&gt;
   ///       &lt;TextBlock Text="Save"/&gt;
   ///    &lt;/StackPanel&gt;
   /// &lt;/Button&gt;
   /// </code>
   /// </example>
   public class GlyphIcon : TextBlock
   {
      static GlyphIcon()
      {
         // Устанавливаем Segoe MDL2 Assets как шрифт по умолчанию
         FontFamilyProperty.OverrideMetadata(
             typeof(GlyphIcon),
             new FrameworkPropertyMetadata(new FontFamily("Segoe MDL2 Assets")));

         // Устанавливаем размер шрифта по умолчанию (16px)
         FontSizeProperty.OverrideMetadata(
             typeof(GlyphIcon),
             new FrameworkPropertyMetadata(16.0));

         // Выравнивание по центру по умолчанию
         VerticalAlignmentProperty.OverrideMetadata(
             typeof(GlyphIcon),
             new FrameworkPropertyMetadata(VerticalAlignment.Center));

         HorizontalAlignmentProperty.OverrideMetadata(
             typeof(GlyphIcon),
             new FrameworkPropertyMetadata(HorizontalAlignment.Center));
      }

      #region Glyph Property

      /// <summary>
      /// Dependency Property для иконки
      /// </summary>
      public static readonly DependencyProperty GlyphProperty =
          DependencyProperty.Register(
              nameof(Glyph),
              typeof(Glyphs),
              typeof(GlyphIcon),
              new PropertyMetadata(Glyphs.Globe, OnGlyphChanged));

      /// <summary>
      /// Иконка для отображения из перечисления Glyphs
      /// </summary>
      public Glyphs Glyph
      {
         get => (Glyphs)GetValue(GlyphProperty);
         set => SetValue(GlyphProperty, value);
      }

      private static void OnGlyphChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is GlyphIcon icon)
         {
            // Преобразуем enum в символ и устанавливаем в Text
            icon.Text = ((Glyphs)e.NewValue).ToSymbol();
         }
      }

      #endregion
   }
}