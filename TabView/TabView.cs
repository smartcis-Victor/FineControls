using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace FineControls
{
   /// <summary>
   /// Композитный контрол для отображения вкладок в стиле Edge/Chrome
   /// Совместим с WinUI3 TabView API
   /// </summary>
   [ContentProperty(nameof(TabItems))]
   public partial class TabView : Control, IAddChild
   {
      private InternalTabViewHeader? _headerPanel;
      private InternalTabView? _contentPanel;

      #region Dependency Properties

      public static readonly DependencyProperty TabStripHeaderProperty =
          DependencyProperty.Register(
              nameof(TabStripHeader),
              typeof(object),
              typeof(TabView),
              new PropertyMetadata(null));

      public static readonly DependencyProperty TabStripFooterProperty =
          DependencyProperty.Register(
              nameof(TabStripFooter),
              typeof(object),
              typeof(TabView),
              new PropertyMetadata(null));

      public static readonly DependencyProperty SelectedIndexProperty =
          DependencyProperty.Register(
              nameof(SelectedIndex),
              typeof(int),
              typeof(TabView),
              new FrameworkPropertyMetadata(
                  -1,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                  OnSelectedIndexChanged));

      public static readonly DependencyProperty HeaderHeightProperty =
          DependencyProperty.Register(
              nameof(HeaderHeight),
              typeof(double),
              typeof(TabView),
              new FrameworkPropertyMetadata(40.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

      public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.Register(
                nameof(HeaderBackground),
                typeof(System.Windows.Media.Brush),
                typeof(TabView),
                new PropertyMetadata(new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0xDE, 0xE1, 0xE6))));

      #endregion

      #region Properties

      /// <summary>
      /// Содержимое левой области заголовка (аналог WinUI3 TabStripHeader)
      /// </summary>
      public object? TabStripHeader
      {
         get => GetValue(TabStripHeaderProperty);
         set => SetValue(TabStripHeaderProperty, value);
      }

      /// <summary>
      /// Содержимое правой области заголовка (аналог WinUI3 TabStripFooter)
      /// </summary>
      public object? TabStripFooter
      {
         get => GetValue(TabStripFooterProperty);
         set => SetValue(TabStripFooterProperty, value);
      }

      /// <summary>
      /// Индекс выбранной вкладки
      /// </summary>
      public int SelectedIndex
      {
         get => (int)GetValue(SelectedIndexProperty);
         set => SetValue(SelectedIndexProperty, value);
      }

      /// <summary>
      /// Выбранная вкладка
      /// </summary>
      public TabViewItem? SelectedItem
      {
         get => _contentPanel?.SelectedItem as TabViewItem;
         set
         {
            if (_contentPanel != null && value != null)
            {
               _contentPanel.SelectedItem = value;
            }
         }
      }

      /// <summary>
      /// Коллекция вкладок (аналог WinUI3 TabItems)
      /// </summary>
      public ItemCollection TabItems
      {
         get
         {
            if (_contentPanel == null)
            {
               // Создаем временный InternalTabView для доступа к Items до OnApplyTemplate
               if (_tempItems == null)
               {
                  _tempViewTab = new InternalTabView();
                  _tempItems = _tempViewTab.Items;
               }
               return _tempItems;
            }
            return _contentPanel.Items;
         }
      }

      private InternalTabView? _tempViewTab;
      private ItemCollection? _tempItems;

      /// <summary>
      /// Высота панели заголовков
      /// </summary>
      public double HeaderHeight
      {
         get => (double)GetValue(HeaderHeightProperty);
         set => SetValue(HeaderHeightProperty, value);
      }

      /// <summary>
      /// Фон панели заголовков
      /// </summary>
      public System.Windows.Media.Brush HeaderBackground
      {
         get => (System.Windows.Media.Brush)GetValue(HeaderBackgroundProperty);
         set => SetValue(HeaderBackgroundProperty, value);
      }

      #endregion

      #region Events

      /// <summary>
      /// Событие изменения выбранной вкладки (аналог WinUI3)
      /// </summary>
      public event SelectionChangedEventHandler? SelectionChanged;

      /// <summary>
      /// Событие изменения коллекции вкладок
      /// </summary>
      public event EventHandler? ItemsChanged;

      #endregion

      static TabView()
      {
         // Регистрируем DefaultStyleKey
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(TabView),
             new FrameworkPropertyMetadata(typeof(TabView)));

         // Загружаем стили
         StylesLoader.EnsureStylesLoaded();
      }

      public TabView()
      {
         // Страховка: загружаем стили при создании первого экземпляра
         StylesLoader.EnsureStylesLoaded();
      }

      #region IAddChild Implementation

      /// <summary>
      /// Добавляет дочерний элемент (для поддержки XAML синтаксиса)
      /// </summary>
      void IAddChild.AddChild(object value)
      {
         if (value is TabViewItem item)
         {
            TabItems.Add(item);
         }
         else
         {
            throw new ArgumentException($"TabView can only contain TabViewItem elements. Got: {value?.GetType().Name}");
         }
      }

      /// <summary>
      /// Добавляет текст (не поддерживается)
      /// </summary>
      void IAddChild.AddText(string text)
      {
         if (!string.IsNullOrWhiteSpace(text))
         {
            throw new NotSupportedException("TabView does not support text content.");
         }
      }

      #endregion

      #region Overrides

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Отписываемся от старых событий
         if (_contentPanel != null)
         {
            _contentPanel.SelectionChanged -= ContentPanel_SelectionChanged;
            _contentPanel.ItemsChanged -= ContentPanel_ItemsChanged;
         }

         // Получаем части template
         _headerPanel = GetTemplateChild("PART_TabHeader") as InternalTabViewHeader;
         _contentPanel = GetTemplateChild("PART_TabContent") as InternalTabView;

         // Переносим элементы из временной коллекции в реальную
         if (_contentPanel != null && _tempItems != null && _tempItems.Count > 0)
         {
            var items = new object[_tempItems.Count];
            _tempItems.CopyTo(items, 0);
            _tempItems.Clear();

            foreach (var item in items)
            {
               _contentPanel.Items.Add(item);
            }

            _tempViewTab = null;
            _tempItems = null;
         }

         // Подписываемся на события
         if (_contentPanel != null)
         {
            _contentPanel.SelectionChanged += ContentPanel_SelectionChanged;
            _contentPanel.ItemsChanged += ContentPanel_ItemsChanged;

            // Синхронизируем SelectedIndex
            if (SelectedIndex >= 0 && SelectedIndex < _contentPanel.Items.Count)
            {
               _contentPanel.SelectedIndex = SelectedIndex;
            }
            // Автоматически выбираем первую вкладку, если ничего не выбрано
            else if (SelectedIndex == -1 && _contentPanel.Items.Count > 0)
            {
               SelectedIndex = 0;
            }

         }

         // Связываем ViewTabHeader с InternalTabView
         if (_headerPanel != null && _contentPanel != null)
         {
            _headerPanel.TabView = _contentPanel;
         }
      }

      #endregion

      #region Event Handlers

      private static void OnSelectedIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is TabView tabView && tabView._contentPanel != null)
         {
            tabView._contentPanel.SelectedIndex = (int)e.NewValue;
         }
      }

      private void ContentPanel_SelectionChanged(object sender, SelectionChangedEventArgs e)
      {
         if (_contentPanel != null)
         {
            SelectedIndex = _contentPanel.SelectedIndex;
         }
         SelectionChanged?.Invoke(this, e);
      }

      private void ContentPanel_ItemsChanged(object? sender, EventArgs e)
      {
         ItemsChanged?.Invoke(this, e);
      }

      #endregion

      #region Public Methods

      /// <summary>
      /// Добавляет новую вкладку
      /// </summary>
      public void AddTab(TabViewItem item)
      {
         if (item == null)
            throw new ArgumentNullException(nameof(item));

         TabItems.Add(item);
      }

      /// <summary>
      /// Добавляет новую вкладку с заданными параметрами
      /// </summary>
      public void AddTab(string title, string glyph, Control? content = null)
      {
         if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

         var item = new TabViewItem
         {
            Title = title,
            Glyph = glyph ?? Glyphs.Globe.ToSymbol(),
            Content = content
         };

         TabItems.Add(item);
      }

      /// <summary>
      /// Удаляет вкладку по индексу
      /// </summary>
      public void RemoveTab(int index)
      {
         if (index >= 0 && index < TabItems.Count)
         {
            TabItems.RemoveAt(index);
         }
      }

      /// <summary>
      /// Удаляет вкладку
      /// </summary>
      public void RemoveTab(TabViewItem item)
      {
         if (item == null)
            throw new ArgumentNullException(nameof(item));

         TabItems.Remove(item);
      }

      #endregion
   }
}
