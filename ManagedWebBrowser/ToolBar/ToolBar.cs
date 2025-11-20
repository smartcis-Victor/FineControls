using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FineControls.ManagedWebBrowser
{
   /// <summary>
   /// Переиспользуемый навигационный тулбар для WebView2 в стиле Edge/Chrome
   /// </summary>
   public class ToolBar : Control
   {
      private Button? _backButton;
      private Button? _forwardButton;
      private Button? _refreshButton;
      private TextBox? _addressBar;

      #region Dependency Properties

      public static readonly DependencyProperty AddressProperty =
          DependencyProperty.Register(
              nameof(Address),
              typeof(string),
              typeof(ToolBar),
              new FrameworkPropertyMetadata(
                  string.Empty,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

      public static readonly DependencyProperty IsAddressReadOnlyProperty =
          DependencyProperty.Register(
              nameof(IsAddressReadOnly),
              typeof(bool),
              typeof(ToolBar),
              new PropertyMetadata(false));

      public static readonly DependencyProperty ShowNavigationButtonsProperty =
          DependencyProperty.Register(
              nameof(ShowNavigationButtons),
              typeof(bool),
              typeof(ToolBar),
              new PropertyMetadata(true, OnShowNavigationButtonsChanged));

      public static readonly DependencyProperty ToolbarFooterProperty =
          DependencyProperty.Register(
              nameof(ToolbarFooter),
              typeof(object),
              typeof(ToolBar),
              new PropertyMetadata(null));

      public static readonly DependencyProperty CanGoBackProperty =
          DependencyProperty.Register(
              nameof(CanGoBack),
              typeof(bool),
              typeof(ToolBar),
              new PropertyMetadata(false, OnCanGoBackChanged));

      public static readonly DependencyProperty CanGoForwardProperty =
          DependencyProperty.Register(
              nameof(CanGoForward),
              typeof(bool),
              typeof(ToolBar),
              new PropertyMetadata(false, OnCanGoForwardChanged));

      #endregion

      #region Properties

      /// <summary>
      /// Текст адресной строки
      /// </summary>
      public string Address
      {
         get => (string)GetValue(AddressProperty);

         set
         {
            if (CheckAccess())
               SetValue(AddressProperty, value);
            else
               Dispatcher.BeginInvoke(() => SetValue(AddressProperty, value));
         }
      }

      /// <summary>
      /// Адресная строка только для чтения
      /// </summary>
      public bool IsAddressReadOnly
      {
         get => (bool)GetValue(IsAddressReadOnlyProperty);
         set => SetValue(IsAddressReadOnlyProperty, value);
      }

      /// <summary>
      /// Показывать кнопки навигации (Back, Forward)
      /// </summary>
      public bool ShowNavigationButtons
      {
         get => (bool)GetValue(ShowNavigationButtonsProperty);
         set => SetValue(ShowNavigationButtonsProperty, value);
      }

      /// <summary>
      /// Содержимое правой области тулбара (для пользовательских кнопок)
      /// Аналог TabView.TabStripFooter
      /// </summary>
      public object? ToolbarFooter
      {
         get => GetValue(ToolbarFooterProperty);
         set => SetValue(ToolbarFooterProperty, value);
      }

      /// <summary>
      /// Можно ли перейти назад (управляет IsEnabled кнопки Back)
      /// </summary>
      public bool CanGoBack
      {
         get => (bool)GetValue(CanGoBackProperty);
         set => SetValue(CanGoBackProperty, value);
      }

      /// <summary>
      /// Можно ли перейти вперед (управляет IsEnabled кнопки Forward)
      /// </summary>
      public bool CanGoForward
      {
         get => (bool)GetValue(CanGoForwardProperty);
         set => SetValue(CanGoForwardProperty, value);
      }

      #endregion

      #region Events

      /// <summary>
      /// Событие нажатия на кнопку "Назад"
      /// </summary>
      public event RoutedEventHandler? BackClicked;

      /// <summary>
      /// Событие нажатия на кнопку "Вперёд"
      /// </summary>
      public event RoutedEventHandler? ForwardClicked;

      /// <summary>
      /// Событие нажатия на кнопку "Обновить"
      /// </summary>
      public event RoutedEventHandler? RefreshClicked;

      /// <summary>
      /// Событие нажатия Enter в адресной строке
      /// </summary>
      public event KeyEventHandler? AddressSubmitted;

      #endregion

      static ToolBar()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(ToolBar),
             new FrameworkPropertyMetadata(typeof(ToolBar)));

         // Загружаем стили FineControls
         StylesLoader.EnsureStylesLoaded();
      }

      public ToolBar()
      {
         // Страховка: загружаем стили при создании экземпляра
         StylesLoader.EnsureStylesLoaded();
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Отписываемся от старых событий
         UnsubscribeEvents();

         // Получаем элементы из Template
         _backButton = GetTemplateChild("PART_BackButton") as Button;
         _forwardButton = GetTemplateChild("PART_ForwardButton") as Button;
         _refreshButton = GetTemplateChild("PART_RefreshButton") as Button;
         _addressBar = GetTemplateChild("PART_AddressBar") as TextBox;

         // Подписываемся на события
         SubscribeEvents();

         // Применяем начальные значения свойств
         UpdateNavigationButtonsVisibility();

         if (_addressBar != null)
         {
            _addressBar.Text = Address;
            _addressBar.IsReadOnly = IsAddressReadOnly;
         }
      }

      #region Event Subscription

      private void SubscribeEvents()
      {
         if (_backButton != null)
            _backButton.Click += OnBackButtonClick;

         if (_forwardButton != null)
            _forwardButton.Click += OnForwardButtonClick;

         if (_refreshButton != null)
            _refreshButton.Click += OnRefreshButtonClick;

         if (_addressBar != null)
         {
            _addressBar.KeyDown += OnAddressBarKeyDown;
            _addressBar.TextChanged += OnAddressBarTextChanged;
         }
      }

      private void UnsubscribeEvents()
      {
         if (_backButton != null)
            _backButton.Click -= OnBackButtonClick;

         if (_forwardButton != null)
            _forwardButton.Click -= OnForwardButtonClick;

         if (_refreshButton != null)
            _refreshButton.Click -= OnRefreshButtonClick;

         if (_addressBar != null)
         {
            _addressBar.KeyDown -= OnAddressBarKeyDown;
            _addressBar.TextChanged -= OnAddressBarTextChanged;
         }
      }

      #endregion

      #region Event Handlers

      private void OnBackButtonClick(object sender, RoutedEventArgs e)
      {
         BackClicked?.Invoke(this, e);
      }

      private void OnForwardButtonClick(object sender, RoutedEventArgs e)
      {
         ForwardClicked?.Invoke(this, e);
      }

      private void OnRefreshButtonClick(object sender, RoutedEventArgs e)
      {
         RefreshClicked?.Invoke(this, e);
      }

      private void OnAddressBarKeyDown(object sender, KeyEventArgs e)
      {
         if (e.Key == Key.Enter)
         {
            AddressSubmitted?.Invoke(this, e);
         }
      }

      private void OnAddressBarTextChanged(object sender, TextChangedEventArgs e)
      {
         if (_addressBar != null)
         {
            Address = _addressBar.Text;
         }
      }

      #endregion

      #region Property Changed Handlers

      private static void OnShowNavigationButtonsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is ToolBar toolbar)
         {
            toolbar.UpdateNavigationButtonsVisibility();
         }
      }

      private static void OnCanGoBackChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is ToolBar toolbar)
         {
            toolbar.UpdateBackButtonState();
         }
      }

      private static void OnCanGoForwardChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is ToolBar toolbar)
         {
            toolbar.UpdateForwardButtonState();
         }
      }

      #endregion

      #region Private Methods

      private void UpdateNavigationButtonsVisibility()
      {
         UpdateBackButtonState();
         UpdateForwardButtonState();
      }

      private void UpdateBackButtonState()
      {
         if (_backButton != null)
         {
            _backButton.Visibility = ShowNavigationButtons && CanGoBack ? Visibility.Visible : Visibility.Collapsed;
         }
      }

      private void UpdateForwardButtonState()
      {
         if (_forwardButton != null)
         {
            _forwardButton.Visibility = ShowNavigationButtons && CanGoForward ? Visibility.Visible : Visibility.Collapsed;
         }
      }

      #endregion
   }
}
