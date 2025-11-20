using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FineControls
{
   /// <summary>
   /// Кнопка с иконкой и текстом для типичных действий (Delete, Add, Save, и т.д.)
   /// </summary>
   public class ActionButton : Button
   {
      #region Dependency Properties

      public static readonly DependencyProperty ActionTypeProperty =
          DependencyProperty.Register(
              nameof(ActionType),
              typeof(ButtonActionType),
              typeof(ActionButton),
              new PropertyMetadata(ButtonActionType.None, OnActionTypeChanged));

      public static readonly DependencyProperty TextProperty =
          DependencyProperty.Register(
              nameof(Text),
              typeof(string),
              typeof(ActionButton),
              new PropertyMetadata(string.Empty));

      public static readonly DependencyProperty GlyphProperty =
          DependencyProperty.Register(
              nameof(Glyph),
              typeof(string),
              typeof(ActionButton),
              new PropertyMetadata(string.Empty));

      public static readonly DependencyProperty ActionForegroundProperty =
          DependencyProperty.Register(
              nameof(ActionForeground),
              typeof(Brush),
              typeof(ActionButton),
              new PropertyMetadata(Brushes.Black));

      #endregion

      #region Properties

      /// <summary>
      /// Тип действия кнопки (определяет иконку и цвет)
      /// </summary>
      public ButtonActionType ActionType
      {
         get => (ButtonActionType)GetValue(ActionTypeProperty);
         set => SetValue(ActionTypeProperty, value);
      }

      /// <summary>
      /// Текст кнопки
      /// </summary>
      public string Text
      {
         get => (string)GetValue(TextProperty);
         set => SetValue(TextProperty, value);
      }

      /// <summary>
      /// Иконка кнопки (символ из Segoe MDL2 Assets)
      /// Используется, если ActionType = None или Custom
      /// Используйте константы из класса Glyphs
      /// </summary>
      public string Glyph
      {
         get => (string)GetValue(GlyphProperty);
         set => SetValue(GlyphProperty, value);
      }

      /// <summary>
      /// Цвет иконки и текста
      /// Автоматически устанавливается при выборе ActionType
      /// </summary>
      public Brush ActionForeground
      {
         get => (Brush)GetValue(ActionForegroundProperty);
         set => SetValue(ActionForegroundProperty, value);
      }
      #endregion

      static ActionButton()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(ActionButton),
             new FrameworkPropertyMetadata(typeof(ActionButton)));

         // Загружаем стили FineControls
         StylesLoader.EnsureStylesLoaded();
      }

      public ActionButton()
      {
         // Страховка: загружаем стили при создании экземпляра
         StylesLoader.EnsureStylesLoaded();
      }

      #region Property Changed Handlers

      private static void OnActionTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is ActionButton button)
         {
            button.UpdateActionAppearance();
         }
      }


      #endregion

      #region Private Methods

      /// <summary>
      /// Обновляет иконку и цвет в зависимости от ActionType
      /// </summary>
      private void UpdateActionAppearance()
      {
         switch (ActionType)
         {
            case ButtonActionType.Delete:
               Glyph = Glyphs.Delete.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(139, 0, 0)); // DarkRed
               break;

            case ButtonActionType.Add:
               Glyph = Glyphs.Add.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(0, 100, 0)); // DarkGreen
               break;

            case ButtonActionType.Save:
               Glyph = Glyphs.Save.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(0, 0, 139)); // DarkBlue
               break;

            case ButtonActionType.Start:
               Glyph = Glyphs.Play.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(0, 128, 0)); // Green
               break;

            case ButtonActionType.Stop:
               Glyph = Glyphs.Stop.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(255, 0, 0)); // Red
               break;

            case ButtonActionType.Cancel:
               Glyph = Glyphs.Cancel.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(255, 0, 0)); // Red
               break;

            case ButtonActionType.Check:
               Glyph = Glyphs.Accept.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(0, 0, 139)); // DarkBlue
               break;

            case ButtonActionType.Reload:
               Glyph = Glyphs.Refresh.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(0, 0, 139)); // DarkBlue
               break;

            case ButtonActionType.Click:
               Glyph = Glyphs.TouchPointer.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(0, 0, 139)); // DarkBlue
               break;

            case ButtonActionType.Download:
               Glyph = Glyphs.Download.ToSymbol();
               ActionForeground = new SolidColorBrush(Color.FromRgb(0, 0, 139)); // DarkBlue
               break;

            case ButtonActionType.None:
            default:
               // Не меняем Glyph и ActionForeground - используем заданные пользователем
               break;
         }
      }

      /// <summary>
      /// Умная конвертация значения в Visibility
      /// Поддерживает bool, Visibility, null
      /// </summary>
      private void UpdateVisibilityFromValue(object? value)
      {
         Visibility newVisibility;

         switch (value)
         {
            // Boolean: true -> Visible, false -> Collapsed
            case bool boolValue:
               newVisibility = boolValue ? Visibility.Visible : Visibility.Collapsed;
               break;

            // Visibility: используем напрямую
            case Visibility visibilityValue:
               newVisibility = visibilityValue;
               break;

            // null: скрываем
            case null:
               newVisibility = Visibility.Collapsed;
               break;

            // Неизвестный тип: пытаемся преобразовать в bool
            default:
               if (bool.TryParse(value.ToString(), out bool parsedBool))
               {
                  newVisibility = parsedBool ? Visibility.Visible : Visibility.Collapsed;
               }
               else
               {
                  // Если не смогли преобразовать - показываем
                  newVisibility = Visibility.Visible;
               }
               break;
         }

         // Устанавливаем базовое свойство Visibility
         Visibility = newVisibility;
      }

      #endregion
   }

   /// <summary>
   /// Типы действий для ActionButton
   /// </summary>
   public enum ButtonActionType
   {
      /// <summary>
      /// Нет предустановленного действия (используется кастомный Glyph и цвет)
      /// </summary>
      None,

      /// <summary>
      /// Удаление (красная корзина)
      /// </summary>
      Delete,

      /// <summary>
      /// Добавление (зеленый плюс)
      /// </summary>
      Add,

      /// <summary>
      /// Сохранение (синяя дискета)
      /// </summary>
      Save,

      /// <summary>
      /// Запуск (зеленый Play)
      /// </summary>
      Start,

      /// <summary>
      /// Остановка (красный Stop)
      /// </summary>
      Stop,

      /// <summary>
      /// Отмена (красный крестик)
      /// </summary>
      Cancel,

      /// <summary>
      /// Проверка (синяя галочка)
      /// </summary>
      Check,

      /// <summary>
      /// Перезагрузка (синяя стрелка)
      /// </summary>
      Reload,

      /// <summary>
      /// Клик/Нажатие (синий указатель)
      /// </summary>
      Click,

      /// <summary>
      /// Скачивание (синяя стрелка вниз)
      /// </summary>
      Download
   }
}
