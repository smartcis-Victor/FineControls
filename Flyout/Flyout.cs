using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace FineControls
{
   /// <summary>
   /// Простой Flyout контрол для отображения всплывающего содержимого.
   /// Замена ModernWpf.Flyout для FineControls.
   /// </summary>
   /// <example>
   /// <code>
   /// // В коде
   /// var flyout = new Flyout 
   /// { 
   ///    Content = myUserControl,
   ///    Placement = PlacementMode.Bottom
   /// };
   /// flyout.Show(targetElement);
   /// 
   /// // Или с лямбдой
   /// flyout.Closed += (s, e) => Console.WriteLine("Flyout closed");
   /// </code>
   /// </example>
   public class Flyout : ContentControl
   {
      private Popup? _popup;
      private Border? _border;

      #region Dependency Properties

      /// <summary>
      /// Элемент-якорь, относительно которого позиционируется Flyout
      /// </summary>
      public static readonly DependencyProperty PlacementTargetProperty =
          DependencyProperty.Register(
              nameof(PlacementTarget),
              typeof(UIElement),
              typeof(Flyout),
              new PropertyMetadata(null));

      /// <summary>
      /// Способ позиционирования Flyout относительно PlacementTarget
      /// </summary>
      public static readonly DependencyProperty PlacementProperty =
          DependencyProperty.Register(
              nameof(Placement),
              typeof(PlacementMode),
              typeof(Flyout),
              new PropertyMetadata(PlacementMode.Bottom));

      /// <summary>
      /// Смещение по горизонтали от PlacementTarget
      /// </summary>
      public static readonly DependencyProperty HorizontalOffsetProperty =
          DependencyProperty.Register(
              nameof(HorizontalOffset),
              typeof(double),
              typeof(Flyout),
              new PropertyMetadata(0.0));

      /// <summary>
      /// Смещение по вертикали от PlacementTarget
      /// </summary>
      public static readonly DependencyProperty VerticalOffsetProperty =
          DependencyProperty.Register(
              nameof(VerticalOffset),
              typeof(double),
              typeof(Flyout),
              new PropertyMetadata(0.0));

      /// <summary>
      /// Открыт ли Flyout
      /// </summary>
      public static readonly DependencyProperty IsOpenProperty =
          DependencyProperty.Register(
              nameof(IsOpen),
              typeof(bool),
              typeof(Flyout),
              new PropertyMetadata(false, OnIsOpenChanged));

      /// <summary>
      /// Закрывать ли Flyout при потере фокуса
      /// </summary>
      public static readonly DependencyProperty StaysOpenProperty =
          DependencyProperty.Register(
              nameof(StaysOpen),
              typeof(bool),
              typeof(Flyout),
              new PropertyMetadata(false));

      #endregion

      #region Properties

      /// <summary>
      /// Элемент-якорь, относительно которого позиционируется Flyout
      /// </summary>
      public UIElement? PlacementTarget
      {
         get => (UIElement?)GetValue(PlacementTargetProperty);
         set => SetValue(PlacementTargetProperty, value);
      }

      /// <summary>
      /// Способ позиционирования Flyout относительно PlacementTarget
      /// </summary>
      public PlacementMode Placement
      {
         get => (PlacementMode)GetValue(PlacementProperty);
         set => SetValue(PlacementProperty, value);
      }

      /// <summary>
      /// Смещение по горизонтали от PlacementTarget
      /// </summary>
      public double HorizontalOffset
      {
         get => (double)GetValue(HorizontalOffsetProperty);
         set => SetValue(HorizontalOffsetProperty, value);
      }

      /// <summary>
      /// Смещение по вертикали от PlacementTarget
      /// </summary>
      public double VerticalOffset
      {
         get => (double)GetValue(VerticalOffsetProperty);
         set => SetValue(VerticalOffsetProperty, value);
      }

      /// <summary>
      /// Открыт ли Flyout
      /// </summary>
      public bool IsOpen
      {
         get => (bool)GetValue(IsOpenProperty);
         set => SetValue(IsOpenProperty, value);
      }

      /// <summary>
      /// Закрывать ли Flyout при потере фокуса
      /// </summary>
      public bool StaysOpen
      {
         get => (bool)GetValue(StaysOpenProperty);
         set => SetValue(StaysOpenProperty, value);
      }

      #endregion

      #region Events

      /// <summary>
      /// Событие открытия Flyout
      /// </summary>
      public event EventHandler? Opened;

      /// <summary>
      /// Событие закрытия Flyout
      /// </summary>
      public event EventHandler? Closed;

      #endregion

      static Flyout()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(Flyout),
             new FrameworkPropertyMetadata(typeof(Flyout)));

         StylesLoader.EnsureStylesLoaded();
      }

      public Flyout()
      {
         Loaded += OnLoaded;
      }

      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         // Создаем Popup при загрузке
         EnsurePopup();
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         EnsurePopup();
      }

      #region Public Methods

      /// <summary>
      /// Показывает Flyout относительно указанного элемента
      /// </summary>
      /// <param name="placementTarget">Элемент-якорь</param>
      public void Show(UIElement placementTarget)
      {
         PlacementTarget = placementTarget ?? throw new ArgumentNullException(nameof(placementTarget));
         IsOpen = true;
      }

      /// <summary>
      /// Показывает Flyout относительно текущего PlacementTarget
      /// </summary>
      public void Show()
      {
         if (PlacementTarget == null)
         {
            throw new InvalidOperationException("PlacementTarget must be set before calling Show()");
         }
         IsOpen = true;
      }

      /// <summary>
      /// Скрывает Flyout
      /// </summary>
      public void Hide()
      {
         IsOpen = false;
      }

      #endregion

      #region Private Methods

      private void EnsurePopup()
      {
         if (_popup != null) return;

         // Создаем Popup
         _popup = new Popup
         {
            AllowsTransparency = true,
            StaysOpen = StaysOpen,
            PlacementTarget = PlacementTarget,
            Placement = Placement,
            HorizontalOffset = HorizontalOffset,
            VerticalOffset = VerticalOffset
         };

         // Создаем Border с тенью для содержимого
         _border = new Border
         {
            Background = Background,
            BorderBrush = BorderBrush,
            BorderThickness = BorderThickness,
            CornerRadius = new CornerRadius(4),
            Padding = Padding,
            Child = new ContentPresenter { Content = Content },
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
               Color = System.Windows.Media.Colors.Black,
               BlurRadius = 10,
               ShadowDepth = 2,
               Opacity = 0.3
            }
         };

         _popup.Child = _border;

         // Подписываемся на события
         _popup.Opened += Popup_Opened;
         _popup.Closed += Popup_Closed;

         // Закрытие по клику вне Flyout
         if (!StaysOpen)
         {
            _popup.Opened += (s, e) =>
            {
               // Добавляем обработчик на главное окно
               if (Application.Current?.MainWindow != null)
               {
                  Application.Current.MainWindow.PreviewMouseDown += Window_PreviewMouseDown;
               }
            };

            _popup.Closed += (s, e) =>
            {
               // Удаляем обработчик
               if (Application.Current?.MainWindow != null)
               {
                  Application.Current.MainWindow.PreviewMouseDown -= Window_PreviewMouseDown;
               }
            };
         }
      }

      private void Window_PreviewMouseDown(object sender, MouseButtonEventArgs e)
      {
         if (_border == null || _popup == null) return;

         // Проверяем, был ли клик вне Flyout
         var source = e.OriginalSource as DependencyObject;
         if (source != null && !IsDescendantOf(source, _border))
         {
            Hide();
         }
      }

      private bool IsDescendantOf(DependencyObject child, DependencyObject parent)
      {
         var current = child;
         while (current != null)
         {
            if (current == parent) return true;
            current = System.Windows.Media.VisualTreeHelper.GetParent(current);
         }
         return false;
      }

      private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is Flyout flyout)
         {
            flyout.UpdatePopupState();
         }
      }

      private void UpdatePopupState()
      {
         EnsurePopup();

         if (_popup == null) return;

         // Синхронизируем свойства с Popup
         _popup.PlacementTarget = PlacementTarget;
         _popup.Placement = Placement;
         _popup.HorizontalOffset = HorizontalOffset;
         _popup.VerticalOffset = VerticalOffset;
         _popup.StaysOpen = StaysOpen;

         // Обновляем содержимое
         if (_border != null)
         {
            _border.Background = Background;
            _border.BorderBrush = BorderBrush;
            _border.BorderThickness = BorderThickness;
            _border.Padding = Padding;

            if (_border.Child is ContentPresenter presenter)
            {
               presenter.Content = Content;
            }
         }

         // Открываем/закрываем
         _popup.IsOpen = IsOpen;
      }

      private void Popup_Opened(object? sender, EventArgs e)
      {
         Opened?.Invoke(this, EventArgs.Empty);
      }

      private void Popup_Closed(object? sender, EventArgs e)
      {
         Closed?.Invoke(this, EventArgs.Empty);
      }

      #endregion

      #region Property Change Handlers

      protected override void OnContentChanged(object oldContent, object newContent)
      {
         base.OnContentChanged(oldContent, newContent);
         UpdatePopupState();
      }

      #endregion
   }
}
