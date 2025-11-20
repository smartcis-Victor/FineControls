using System.Windows;
using System.Windows.Controls;

namespace FineControls.ManagedWebBrowser
{
   /// <summary>
   /// Типы кнопок тулбара (определяют цветовую схему)
   /// </summary>
   public enum ToolbarButtonType
   {
      /// <summary>
      /// Обычная кнопка (серая)
      /// </summary>
      Normal,

      /// <summary>
      /// Акцентная кнопка (синяя) - для важных действий
      /// </summary>
      Accent,

      /// <summary>
      /// Кнопка успешного действия (зелёная) - для позитивных действий
      /// </summary>
      Success,

      /// <summary>
      /// Кнопка опасного действия (красная) - для деструктивных действий
      /// </summary>
      Danger
   }

   /// <summary>
   /// Кнопка для ToolBar со встроенными стилями и поддержкой иконок
   /// </summary>
   public class ToolbarButton : Button
   {
      #region Dependency Properties

      public static readonly DependencyProperty GlyphProperty =
          DependencyProperty.Register(
              nameof(Glyph),
              typeof(string),
              typeof(ToolbarButton),
              new PropertyMetadata(string.Empty));

      public static readonly DependencyProperty ButtonTypeProperty =
          DependencyProperty.Register(
              nameof(ButtonType),
              typeof(ToolbarButtonType),
              typeof(ToolbarButton),
              new PropertyMetadata(ToolbarButtonType.Normal));

      #endregion

      #region Properties

      /// <summary>
      /// Иконка кнопки (символ из Segoe MDL2 Assets)
      /// Используйте константы из класса Glyphs, например: Glyphs.Home, Glyphs.Settings
      /// </summary>
      public string Glyph
      {
         get => (string)GetValue(GlyphProperty);
         set => SetValue(GlyphProperty, value);
      }

      /// <summary>
      /// Тип кнопки (определяет цветовую схему)
      /// </summary>
      public ToolbarButtonType ButtonType
      {
         get => (ToolbarButtonType)GetValue(ButtonTypeProperty);
         set => SetValue(ButtonTypeProperty, value);
      }

      #endregion

      static ToolbarButton()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(ToolbarButton),
             new FrameworkPropertyMetadata(typeof(ToolbarButton)));

         // Загружаем стили FineControls
         StylesLoader.EnsureStylesLoaded();
      }

      public ToolbarButton()
      {
         // Страховка: загружаем стили при создании экземпляра
         StylesLoader.EnsureStylesLoaded();
      }
   }
}
