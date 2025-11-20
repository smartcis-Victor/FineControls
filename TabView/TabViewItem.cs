using System;
using System.Windows.Controls;
using System.Windows.Markup;

namespace FineControls
{

   /// <summary>
   /// Элемент вкладки для TabView (совместимый с WinUI3 API)
   /// </summary>
   public class TabViewItem : TabItem
   {
      private string _glyph = Glyphs.Globe.ToSymbol();
      private string _title = string.Empty;

      /// <summary>
      /// Callback для уведомления InternalTabView об изменении заголовка
      /// </summary>
      public Action? HeaderUpdated;

      /// <summary>
      /// Иконка вкладки (символ из Segoe MDL2 Assets)
      /// Используйте константы из класса Glyphs, например: Glyphs.Globe, Glyphs.Page
      /// </summary>
      public string Glyph
      {
         get => _glyph;
         set
         {
            _glyph = value;
            UpdateHeader();
         }
      }

      /// <summary>
      /// Заголовок вкладки
      /// </summary>
      public string Title
      {
         get => _title;
         set
         {
            _title = value;
            UpdateHeader();
         }
      }

      /// <summary>
      /// Обновляет Header для отображения в TabControl
      /// </summary>
      private void UpdateHeader()
      {
         // Для простого отображения в стандартных заголовках TabControl
         Header = $"{Glyph} {Title}";
         HeaderUpdated?.Invoke();
      }
   }
}
