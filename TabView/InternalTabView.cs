using System;
using System.Collections.Specialized;
using System.Windows.Controls;

namespace FineControls
{
   /// <summary>
   /// Контрол для отображения вкладок (только контент, без заголовков)
   /// </summary>
   internal partial class InternalTabView : TabControl
   {
      static InternalTabView()
      {
         // Попытка загрузить стили рано (может не сработать, если Application ещё не создан)
         StylesLoader.EnsureStylesLoaded();
      }

      public InternalTabView()
      {
         // Страховка: загружаем стили при создании первого экземпляра
         StylesLoader.EnsureStylesLoaded();
      }

      /// <summary>
      /// Событие изменения коллекции вкладок (добавление/удаление/изменение заголовка)
      /// </summary>
      public event EventHandler? ItemsChanged;

      /// <summary>
      /// Добавляет новую вкладку
      /// </summary>
      public void AddTab(TabViewItem tab)
      {
         if (tab == null)
            throw new ArgumentNullException(nameof(tab));

         tab.HeaderUpdated = OnItemsChanged;
         Items.Add(tab);
      }

      /// <summary>
      /// Добавляет новую вкладку с заданными параметрами
      /// </summary>
      public void AddTab(string header, string glyph, Control? content = null)
      {
         if (string.IsNullOrWhiteSpace(header))
            throw new ArgumentException("Header cannot be empty", nameof(header));

         var tab = new TabViewItem
         {
            Title = header,
            Glyph = glyph ?? Glyphs.Globe.ToSymbol(),
            Content = content,
            HeaderUpdated = OnItemsChanged,
         };

         Items.Add(tab);
      }

      /// <summary>
      /// Удаляет вкладку по индексу
      /// </summary>
      public void RemoveTab(int index)
      {
         if (index >= 0 && index < Items.Count)
         {
            if (Items[index] is TabViewItem item)
            {
               item.HeaderUpdated = null; // Очищаем callback
            }
            Items.RemoveAt(index);
         }
      }

      /// <summary>
      /// Удаляет вкладку
      /// </summary>
      public void RemoveTab(TabViewItem item)
      {
         if (item == null)
            throw new ArgumentNullException(nameof(item));

         if (Items.Contains(item))
         {
            item.HeaderUpdated = null; // Очищаем callback
            Items.Remove(item);
         }
      }

      protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
      {
         base.OnItemsChanged(e);
         foreach (TabViewItem item in Items)
            if (item.HeaderUpdated == null)
               item.HeaderUpdated = OnItemsChanged;

         if (Items.Count == 0)
         {
            SelectedIndex = -1;
         }
         else if (SelectedIndex >= Items.Count || SelectedIndex == -1)
         {
            SelectedIndex = 0;
         }
         OnItemsChanged();
      }

      /// <summary>
      /// Уведомляет наблюдателей об изменении коллекции
      /// </summary>
      protected virtual void OnItemsChanged()
      {
         ItemsChanged?.Invoke(this, EventArgs.Empty);
      }
   }
}
