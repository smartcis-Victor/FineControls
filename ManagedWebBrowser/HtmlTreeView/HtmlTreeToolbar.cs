using System.Windows;
using System.Windows.Controls;

namespace FineControls.ManagedWebBrowser
{
   /// <summary>
   /// Панель инструментов для HtmlTreeView
   /// Содержит кнопки: Refresh, Expand All, Collapse All
   /// </summary>
   public class HtmlTreeToolbar : Control
   {
      private ActionButton? _refreshButton;
      private ActionButton? _expandAllButton;
      private ActionButton? _collapseAllButton;

      #region Dependency Properties

      public static readonly DependencyProperty ToolbarContentProperty =
          DependencyProperty.Register(
              nameof(ToolbarContent),
              typeof(object),
              typeof(HtmlTreeToolbar),
              new PropertyMetadata(null));

      #endregion

      #region Properties

      /// <summary>
      /// Дополнительный контент справа (для кастомных кнопок)
      /// </summary>
      public object? ToolbarContent
      {
         get => GetValue(ToolbarContentProperty);
         set => SetValue(ToolbarContentProperty, value);
      }

      #endregion

      #region Events

      /// <summary>
      /// Событие нажатия кнопки Refresh
      /// </summary>
      public event RoutedEventHandler? RefreshClicked;

      /// <summary>
      /// Событие нажатия кнопки Expand All
      /// </summary>
      public event RoutedEventHandler? ExpandAllClicked;

      /// <summary>
      /// Событие нажатия кнопки Collapse All
      /// </summary>
      public event RoutedEventHandler? CollapseAllClicked;

      #endregion

      static HtmlTreeToolbar()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(HtmlTreeToolbar),
             new FrameworkPropertyMetadata(typeof(HtmlTreeToolbar)));

         StylesLoader.EnsureStylesLoaded();
      }

      public HtmlTreeToolbar()
      {
         StylesLoader.EnsureStylesLoaded();
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Отписываемся от старых событий
         UnsubscribeEvents();

         // Получаем кнопки из template
         _refreshButton = GetTemplateChild("PART_RefreshButton") as ActionButton;
         _expandAllButton = GetTemplateChild("PART_ExpandAllButton") as ActionButton;
         _collapseAllButton = GetTemplateChild("PART_CollapseAllButton") as ActionButton;

         // Подписываемся на события
         SubscribeEvents();
      }

      private void SubscribeEvents()
      {
         if (_refreshButton != null)
            _refreshButton.Click += OnRefreshButtonClick;

         if (_expandAllButton != null)
            _expandAllButton.Click += OnExpandAllButtonClick;

         if (_collapseAllButton != null)
            _collapseAllButton.Click += OnCollapseAllButtonClick;
      }

      private void UnsubscribeEvents()
      {
         if (_refreshButton != null)
            _refreshButton.Click -= OnRefreshButtonClick;

         if (_expandAllButton != null)
            _expandAllButton.Click -= OnExpandAllButtonClick;

         if (_collapseAllButton != null)
            _collapseAllButton.Click -= OnCollapseAllButtonClick;
      }

      private void OnRefreshButtonClick(object sender, RoutedEventArgs e)
      {
         RefreshClicked?.Invoke(this, e);
      }

      private void OnExpandAllButtonClick(object sender, RoutedEventArgs e)
      {
         ExpandAllClicked?.Invoke(this, e);
      }

      private void OnCollapseAllButtonClick(object sender, RoutedEventArgs e)
      {
         CollapseAllClicked?.Invoke(this, e);
      }
   }
}
