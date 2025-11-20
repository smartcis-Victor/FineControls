using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FineControls
{
   /// Кнопки управления окном (Minimize, Maximize/Restore, Close) для размещения в заголовке
   /// </summary>
   public class WindowCaptionButtons : Control
   {
      private Button? _minimizeButton;
      private Button? _maximizeButton;
      private Button? _closeButton;
      private System.Windows.Window? _targetWindow;

      static WindowCaptionButtons()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(WindowCaptionButtons),
             new FrameworkPropertyMetadata(typeof(WindowCaptionButtons)));

         StylesLoader.EnsureStylesLoaded();
      }

      public WindowCaptionButtons()
      {
         Loaded += OnLoaded;
      }

      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         // Находим родительское окно
         _targetWindow = Window.GetWindow(this);

         if (_targetWindow != null)
         {
            // Подписываемся на изменение состояния окна для обновления иконки maximize/restore
            _targetWindow.StateChanged += OnWindowStateChanged;
            UpdateMaximizeIcon();
         }
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Отписываемся от старых событий
         if (_minimizeButton != null)
            _minimizeButton.Click -= MinimizeButton_Click;
         if (_maximizeButton != null)
            _maximizeButton.Click -= MaximizeButton_Click;
         if (_closeButton != null)
            _closeButton.Click -= CloseButton_Click;

         // Получаем кнопки из template
         _minimizeButton = GetTemplateChild("PART_MinimizeButton") as Button;
         _maximizeButton = GetTemplateChild("PART_MaximizeButton") as Button;
         _closeButton = GetTemplateChild("PART_CloseButton") as Button;

         // Подписываемся на события
         if (_minimizeButton != null)
            _minimizeButton.Click += MinimizeButton_Click;
         if (_maximizeButton != null)
            _maximizeButton.Click += MaximizeButton_Click;
         if (_closeButton != null)
            _closeButton.Click += CloseButton_Click;

         UpdateMaximizeIcon();
      }

      private void MinimizeButton_Click(object sender, RoutedEventArgs e)
      {
         if (_targetWindow != null)
            _targetWindow.WindowState = WindowState.Minimized;
      }

      private void MaximizeButton_Click(object sender, RoutedEventArgs e)
      {
         if (_targetWindow != null)
         {
            _targetWindow.WindowState = _targetWindow.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
         }
      }

      private void CloseButton_Click(object sender, RoutedEventArgs e)
      {
         if (_targetWindow != null)
            _targetWindow.Close();
      }

      private void OnWindowStateChanged(object? sender, EventArgs e)
      {
         UpdateMaximizeIcon();
      }

      private void UpdateMaximizeIcon()
      {
         if (_maximizeButton == null || _targetWindow == null)
            return;

         // Меняем иконку в зависимости от состояния окна
         var textBlock = _maximizeButton.Content as TextBlock;
         if (textBlock != null)
         {
            // E922 = Maximize, E923 = Restore
            textBlock.Text = _targetWindow.WindowState == WindowState.Maximized ? "\uE923" : "\uE922";
         }
      }
   }
}
