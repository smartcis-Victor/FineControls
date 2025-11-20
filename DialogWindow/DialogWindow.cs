using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FineControls
{
   /// <summary>
   /// Результат закрытия диалога
   /// </summary>
   public enum DialogWindowResult
   {
      /// <summary>Нажата основная кнопка (Primary)</summary>
      Primary,
      /// <summary>Нажата вторичная кнопка (Secondary)</summary>
      Secondary,
      /// <summary>Диалог закрыт без выбора (Close button, Esc, X)</summary>
      None
   }

   /// <summary>
   /// Какая кнопка должна быть выбрана по умолчанию
   /// </summary>
   public enum DialogButton
   {
      /// <summary>Фокус на основной кнопке</summary>
      Primary,
      /// <summary>Фокус на вторичной кнопке</summary>
      Secondary,
      /// <summary>Фокус на кнопке закрытия</summary>
      Close,
      /// <summary>Нет фокуса</summary>
      None
   }

   /// <summary>
   /// Модальный диалог с асинхронным API (замена ModernWpf.ContentDialog).
   /// Поддерживает до 3 кнопок, произвольный контент и иконки.
   /// Стилизован в стиле DevTools.
   /// </summary>
   /// <example>
   /// <code>
   /// // Простое подтверждение
   /// var dialog = new DialogWindow
   /// {
   ///     Title = "Подтверждение",
   ///     Content = "Вы уверены?",
   ///     PrimaryButtonText = "Да",
   ///     SecondaryButtonText = "Нет",
   ///     DefaultButton = DialogButton.Primary
   /// };
   /// 
   /// var result = await dialog.ShowAsync();
   /// if (result == DialogWindowResult.Primary)
   /// {
   ///     // Пользователь нажал "Да"
   /// }
   /// 
   /// // С иконкой и кастомным контентом
   /// var dialog = new DialogWindow
   /// {
   ///     Title = "Ошибка",
   ///     GlyphIcon = Glyphs.Error,
   ///     Content = new TextBlock 
   ///     { 
   ///         Text = "Произошла ошибка при загрузке",
   ///         TextWrapping = TextWrapping.Wrap 
   ///     },
   ///     CloseButtonText = "OK"
   /// };
   /// 
   /// await dialog.ShowAsync();
   /// </code>
   /// </example>
   public class DialogWindow : Window
   {
      private TaskCompletionSource<DialogWindowResult> _taskCompletionSource;
      private Button? _primaryButton;
      private Button? _secondaryButton;
      private Button? _closeButton;
      private ContentControl? _iconControl;

      #region Dependency Properties

      public static readonly DependencyProperty DialogTitleProperty =
          DependencyProperty.Register(
              nameof(DialogTitle),
              typeof(string),
              typeof(DialogWindow),
              new PropertyMetadata(string.Empty));

      public static readonly DependencyProperty DialogContentProperty =
          DependencyProperty.Register(
              nameof(DialogContent),
              typeof(object),
              typeof(DialogWindow),
              new PropertyMetadata(null));

      public static readonly DependencyProperty GlyphIconProperty =
          DependencyProperty.Register(
              nameof(GlyphIcon),
              typeof(Glyphs?),
              typeof(DialogWindow),
              new PropertyMetadata(null, OnGlyphIconChanged));

      public static readonly DependencyProperty PrimaryButtonTextProperty =
          DependencyProperty.Register(
              nameof(PrimaryButtonText),
              typeof(string),
              typeof(DialogWindow),
              new PropertyMetadata(string.Empty));

      public static readonly DependencyProperty SecondaryButtonTextProperty =
          DependencyProperty.Register(
              nameof(SecondaryButtonText),
              typeof(string),
              typeof(DialogWindow),
              new PropertyMetadata(string.Empty));

      public static readonly DependencyProperty CloseButtonTextProperty =
          DependencyProperty.Register(
              nameof(CloseButtonText),
              typeof(string),
              typeof(DialogWindow),
              new PropertyMetadata(string.Empty));

      public static readonly DependencyProperty DefaultButtonProperty =
          DependencyProperty.Register(
              nameof(DefaultButton),
              typeof(DialogButton),
              typeof(DialogWindow),
              new PropertyMetadata(DialogButton.Primary));

      #endregion

      #region Properties

      /// <summary>
      /// Заголовок диалога
      /// </summary>
      public string DialogTitle
      {
         get => (string)GetValue(DialogTitleProperty);
         set => SetValue(DialogTitleProperty, value);
      }

      /// <summary>
      /// Содержимое диалога (может быть строка, TextBlock, или любой другой UIElement)
      /// </summary>
      public object DialogContent
      {
         get => GetValue(DialogContentProperty);
         set => SetValue(DialogContentProperty, value);
      }

      /// <summary>
      /// Иконка диалога (из перечисления Glyphs)
      /// </summary>
      public Glyphs? GlyphIcon
      {
         get => (Glyphs?)GetValue(GlyphIconProperty);
         set => SetValue(GlyphIconProperty, value);
      }

      /// <summary>
      /// Текст основной кнопки (обычно "OK", "Да", "Сохранить")
      /// </summary>
      public string PrimaryButtonText
      {
         get => (string)GetValue(PrimaryButtonTextProperty);
         set => SetValue(PrimaryButtonTextProperty, value);
      }

      /// <summary>
      /// Текст вторичной кнопки (обычно "Отмена", "Нет")
      /// </summary>
      public string SecondaryButtonText
      {
         get => (string)GetValue(SecondaryButtonTextProperty);
         set => SetValue(SecondaryButtonTextProperty, value);
      }

      /// <summary>
      /// Текст кнопки закрытия (обычно "Закрыть", "Отмена")
      /// </summary>
      public string CloseButtonText
      {
         get => (string)GetValue(CloseButtonTextProperty);
         set => SetValue(CloseButtonTextProperty, value);
      }

      /// <summary>
      /// Какая кнопка должна быть в фокусе по умолчанию
      /// </summary>
      public DialogButton DefaultButton
      {
         get => (DialogButton)GetValue(DefaultButtonProperty);
         set => SetValue(DefaultButtonProperty, value);
      }

      #endregion

      #region Events

      /// <summary>
      /// Событие нажатия на Primary кнопку (до закрытия диалога)
      /// </summary>
      public event RoutedEventHandler? PrimaryButtonClick;

      /// <summary>
      /// Событие нажатия на Secondary кнопку (до закрытия диалога)
      /// </summary>
      public event RoutedEventHandler? SecondaryButtonClick;

      /// <summary>
      /// Событие нажатия на Close кнопку (до закрытия диалога)
      /// </summary>
      public event RoutedEventHandler? CloseButtonClick;

      #endregion

      static DialogWindow()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(DialogWindow),
             new FrameworkPropertyMetadata(typeof(DialogWindow)));

         StylesLoader.EnsureStylesLoaded();
      }

      public DialogWindow()
      {
         StylesLoader.EnsureStylesLoaded();

         // Настройки окна
         WindowStartupLocation = WindowStartupLocation.CenterOwner;
         ShowInTaskbar = false;
         ResizeMode = ResizeMode.NoResize;
         SizeToContent = SizeToContent.WidthAndHeight;
         WindowStyle = WindowStyle.None;

         Width = 480;
         MinWidth = 320;
         MaxWidth = 640;
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Получаем элементы из template
         _primaryButton = GetTemplateChild("PART_PrimaryButton") as Button;
         _secondaryButton = GetTemplateChild("PART_SecondaryButton") as Button;
         _closeButton = GetTemplateChild("PART_CloseButton") as Button;
         _iconControl = GetTemplateChild("PART_IconControl") as ContentControl;

         // Подписываемся на события кнопок
         if (_primaryButton != null)
            _primaryButton.Click += PrimaryButton_Click;

         if (_secondaryButton != null)
            _secondaryButton.Click += SecondaryButton_Click;

         if (_closeButton != null)
            _closeButton.Click += CloseButton_Click;

         // Обновляем иконку
         UpdateIcon();

         // Устанавливаем фокус на кнопку по умолчанию
         Loaded += (s, e) => SetDefaultButtonFocus();
      }

      #region ShowAsync

      /// <summary>
      /// Асинхронно показывает диалог и возвращает результат
      /// </summary>
      /// <returns>Результат выбора пользователя</returns>
      public Task<DialogWindowResult> ShowAsync()
      {
         _taskCompletionSource = new TaskCompletionSource<DialogWindowResult>();

         // Показываем как модальное окно
         ShowDialog();

         return _taskCompletionSource.Task;
      }

      /// <summary>
      /// Асинхронно показывает диалог с указанным владельцем
      /// </summary>
      public Task<DialogWindowResult> ShowAsync(Window owner)
      {
         Owner = owner;
         return ShowAsync();
      }

      #endregion

      #region Event Handlers

      private void PrimaryButton_Click(object sender, RoutedEventArgs e)
      {
         // Вызываем событие до закрытия диалога
         PrimaryButtonClick?.Invoke(this, e);

         CompleteDialog(DialogWindowResult.Primary);
      }

      private void SecondaryButton_Click(object sender, RoutedEventArgs e)
      {
         // Вызываем событие до закрытия диалога
         SecondaryButtonClick?.Invoke(this, e);

         CompleteDialog(DialogWindowResult.Secondary);
      }

      private void CloseButton_Click(object sender, RoutedEventArgs e)
      {
         // Вызываем событие до закрытия диалога
         CloseButtonClick?.Invoke(this, e);

         CompleteDialog(DialogWindowResult.None);
      }

      protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
      {
         base.OnClosing(e);

         // Если диалог закрывается не через кнопки (X, Esc)
         if (_taskCompletionSource != null && !_taskCompletionSource.Task.IsCompleted)
         {
            _taskCompletionSource.SetResult(DialogWindowResult.None);
         }
      }

      #endregion

      #region Private Methods

      private void CompleteDialog(DialogWindowResult result)
      {
         _taskCompletionSource?.SetResult(result);
         DialogResult = true;
         Close();
      }

      private void SetDefaultButtonFocus()
      {
         Button? buttonToFocus = DefaultButton switch
         {
            DialogButton.Primary => _primaryButton,
            DialogButton.Secondary => _secondaryButton,
            DialogButton.Close => _closeButton,
            _ => null
         };

         if (buttonToFocus != null && buttonToFocus.Visibility == Visibility.Visible)
         {
            buttonToFocus.Focus();
         }
      }

      private static void OnGlyphIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is DialogWindow dialog)
         {
            dialog.UpdateIcon();
         }
      }

      private void UpdateIcon()
      {
         if (_iconControl == null) return;

         if (GlyphIcon.HasValue)
         {
            var icon = new GlyphIcon
            {
               Glyph = GlyphIcon.Value,
               FontSize = 32
            };
            _iconControl.Content = icon;
            _iconControl.Visibility = Visibility.Visible;
         }
         else
         {
            _iconControl.Visibility = Visibility.Collapsed;
         }
      }

      #endregion

      #region Static Helper Methods

      /// <summary>
      /// Показывает простое информационное сообщение
      /// </summary>
      public static Task ShowMessageAsync(string title, string message, Window owner = null)
      {
         var dialog = new DialogWindow
         {
            DialogTitle = title,
            DialogContent = message,
            CloseButtonText = "OK",
            Owner = owner
         };

         return dialog.ShowAsync();
      }

      /// <summary>
      /// Показывает диалог подтверждения (Да/Нет)
      /// </summary>
      public static Task<DialogWindowResult> ShowConfirmationAsync(
         string title,
         string message,
         string yesText = "Да",
         string noText = "Нет",
         Window owner = null)
      {
         var dialog = new DialogWindow
         {
            DialogTitle = title,
            DialogContent = message,
            PrimaryButtonText = yesText,
            SecondaryButtonText = noText,
            DefaultButton = DialogButton.Primary,
            GlyphIcon = Glyphs.Warning,
            Owner = owner
         };

         return dialog.ShowAsync();
      }

      /// <summary>
      /// Показывает диалог с ошибкой
      /// </summary>
      public static Task ShowErrorAsync(string title, string message, Window owner = null)
      {
         var dialog = new DialogWindow
         {
            DialogTitle = title,
            DialogContent = message,
            CloseButtonText = "OK",
            GlyphIcon = Glyphs.Error,
            Owner = owner
         };

         return dialog.ShowAsync();
      }

      /// <summary>
      /// Показывает диалог с предупреждением
      /// </summary>
      public static Task ShowWarningAsync(string title, string message, Window owner = null)
      {
         var dialog = new DialogWindow
         {
            DialogTitle = title,
            DialogContent = message,
            CloseButtonText = "OK",
            GlyphIcon = Glyphs.Warning,
            Owner = owner
         };

         return dialog.ShowAsync();
      }

      /// <summary>
      /// Показывает информационный диалог
      /// </summary>
      public static Task ShowInfoAsync(string title, string message, Window owner = null)
      {
         var dialog = new DialogWindow
         {
            DialogTitle = title,
            DialogContent = message,
            CloseButtonText = "OK",
            GlyphIcon = Glyphs.Info,
            Owner = owner
         };

         return dialog.ShowAsync();
      }

      #endregion
   }
}