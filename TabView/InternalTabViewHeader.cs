using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace FineControls
{

   /// <summary>
   /// Панель заголовков вкладок в стиле Edge
   /// Зависит от InternalTabView и синхронизируется с ним
   /// </summary>
   internal class InternalTabViewHeader : Control
   {
      private ItemsControl? _tabHeaders;

      #region Dependency Properties

      public static readonly DependencyProperty TabViewProperty =
          DependencyProperty.Register(
              nameof(TabView),
              typeof(InternalTabView),
              typeof(InternalTabViewHeader),
              new PropertyMetadata(null, OnTabViewChanged));

      public static readonly DependencyProperty SelectedIndexProperty =
          DependencyProperty.Register(
              nameof(SelectedIndex),
              typeof(int),
              typeof(InternalTabViewHeader),
              new FrameworkPropertyMetadata(
                  -1,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                  OnSelectedIndexChanged));

      #endregion

      #region Properties

      /// <summary>
      /// Ссылка на главный контрол InternalTabView
      /// </summary>
      public InternalTabView? TabView
      {
         get => (InternalTabView?)GetValue(TabViewProperty);
         set => SetValue(TabViewProperty, value);
      }

      /// <summary>
      /// Индекс выбранной вкладки (синхронизируется с InternalTabView.SelectedIndex)
      /// </summary>
      public int SelectedIndex
      {
         get => (int)GetValue(SelectedIndexProperty);
         set => SetValue(SelectedIndexProperty, value);
      }

      /// <summary>
      /// Коллекция ViewModel для заголовков вкладок
      /// </summary>
      private ObservableCollection<Item> _tabs { get; } = new();

      #endregion

      static InternalTabViewHeader()
      {
         // Загружаем стили
         StylesLoader.EnsureStylesLoaded();
      }

      public InternalTabViewHeader()
      {
         // Загружаем стили при создании экземпляра (страховка)
         StylesLoader.EnsureStylesLoaded();
      }

      #region Overrides

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Получаем ItemsControl из Template
         _tabHeaders = GetTemplateChild("PART_TabHeaders") as ItemsControl;

         if (_tabHeaders != null)
         {
            // Устанавливаем ItemsSource для ItemsControl
            _tabHeaders.ItemsSource = _tabs;
         }
      }

      #endregion

      #region Property Changed Handlers

      private static void OnTabViewChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var panel = (InternalTabViewHeader)d;

         // Отписываемся от старого InternalTabView
         if (e.OldValue is InternalTabView oldTab)
         {
            oldTab.ItemsChanged -= panel.ViewTab_ItemsChanged;
            oldTab.SelectionChanged -= panel.ViewTab_SelectionChanged;
         }

         // Подписываемся на новый InternalTabView
         if (e.NewValue is InternalTabView newTab)
         {
            newTab.ItemsChanged += panel.ViewTab_ItemsChanged;
            newTab.SelectionChanged += panel.ViewTab_SelectionChanged;
            panel.SyncTabsFromViewTab();
         }
      }

      private static void OnSelectedIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var panel = (InternalTabViewHeader)d;
         int newIndex = (int)e.NewValue;

         // Обновляем IsSelected для всех Item
         for (int i = 0; i < panel._tabs.Count; i++)
         {
            panel._tabs[i].IsSelected = (i == newIndex);
         }
      }

      #endregion

      #region Event Handlers

      /// <summary>
      /// Обработчик изменения коллекции вкладок в InternalTabView
      /// </summary>
      private void ViewTab_ItemsChanged(object? sender, EventArgs e)
      {
         SyncTabsFromViewTab();
      }

      /// <summary>
      /// Обработчик изменения выбранной вкладки в InternalTabView
      /// </summary>
      private void ViewTab_SelectionChanged(object sender, SelectionChangedEventArgs e)
      {
         if (TabView != null)
         {
            SelectedIndex = TabView.SelectedIndex;
         }
      }

      /// <summary>
      /// Обработчик изменения свойств Item
      /// </summary>
      private void TabViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
      {
         if (e.PropertyName == nameof(Item.IsSelected) && sender is Item tab)
         {
            if (tab.IsSelected)
            {
               int index = _tabs.IndexOf(tab);
               if (index >= 0 && SelectedIndex != index)
               {
                  SelectedIndex = index; // Через TwoWay привязку изменит InternalTabView.SelectedIndex
               }
            }
         }
      }

      #endregion

      #region Private Methods

      /// <summary>
      /// Синхронизирует коллекцию _tabs с Items из InternalTabView (инкрементальное обновление)
      /// </summary>
      private void SyncTabsFromViewTab()
      {
         if (TabView == null) return;

         int i = 0;

         // Обновляем существующие
         for (; i < TabView.Items.Count && i < _tabs.Count; i++)
         {
            if (TabView.Items[i] is TabViewItem item)
            {
               var vm = _tabs[i];
               vm.Header = item.Title;
               vm.Glyph = item.Glyph;
               vm.IsSelected = i == TabView.SelectedIndex;
            }
         }

         // Удаляем лишние
         while (i < _tabs.Count)
         {
            var vm = _tabs[i];
            vm.PropertyChanged -= TabViewModel_PropertyChanged;
            _tabs.Remove(vm);
         }

         // Добавляем новые
         for (; i < TabView.Items.Count; i++)
         {
            Item vm;
            if (TabView.Items[i] is TabViewItem item)
            {
               vm = new Item
               {
                  Header = item.Title,
                  Glyph = item.Glyph,
                  IsSelected = i == TabView.SelectedIndex,
               };
            }
            else
            {
               vm = new Item
               {
                  Header = "???",
                  IsSelected = i == TabView.SelectedIndex,
               };
            }

            vm.PropertyChanged += TabViewModel_PropertyChanged;
            _tabs.Add(vm);
         }
      }

      #endregion

      /// <summary>
      /// ViewModel для одной вкладки
      /// </summary>
      public class Item : INotifyPropertyChanged
      {
         private string _header = string.Empty;
         private string _glyph = Glyphs.Globe.ToSymbol();
         private bool _isSelected;
         private UserControl? _content;

         /// <summary>
         /// Заголовок вкладки
         /// </summary>
         public string Header
         {
            get => _header;
            set => Set(ref _header, value);
         }

         /// <summary>
         /// Иконка вкладки (символ из Segoe MDL2 Assets)
         /// </summary>
         public string Glyph
         {
            get => _glyph;
            set => Set(ref _glyph, value);
         }

         /// <summary>
         /// Выбрана ли вкладка (для RadioButton)
         /// </summary>
         public bool IsSelected
         {
            get => _isSelected;
            set => Set(ref _isSelected, value);
         }

         /// <summary>
         /// Содержимое вкладки (UserControl)
         /// </summary>
         public UserControl? Content
         {
            get => _content;
            set => Set(ref _content, value);
         }

         #region INotifyPropertyChanged
         public event PropertyChangedEventHandler? PropertyChanged;

         /// <summary>
         /// Уведомляет UI об изменении свойства
         /// </summary>
         /// <param name="propertyName">Имя свойства (заполняется автоматически)</param>
         protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
         {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
         }

         /// <summary>
         /// Устанавливает значение свойства и уведомляет UI при изменении
         /// </summary>
         /// <returns>true если значение изменилось</returns>
         protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
         {
            if (Equals(field, value))
               return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
         }
         #endregion
      }

   }
}
