using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FineControls
{
   /// <summary>
   /// Контрол для ввода целых чисел с кнопками +/- в стиле DevTools.
   /// Поддерживает валидацию диапазона Min/Max и пошаговое изменение.
   /// </summary>
   public class NumberBox : Control
   {
      private TextBox? _textBox;
      private Button? _incrementButton;
      private Button? _decrementButton;

      #region Dependency Properties

      /// <summary>
      /// Текущее значение
      /// </summary>
      public static readonly DependencyProperty ValueProperty =
          DependencyProperty.Register(
              nameof(Value),
              typeof(int),
              typeof(NumberBox),
              new FrameworkPropertyMetadata(
                  0,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                  OnValueChanged,
                  CoerceValue));

      /// <summary>
      /// Минимальное значение
      /// </summary>
      public static readonly DependencyProperty MinimumProperty =
          DependencyProperty.Register(
              nameof(Minimum),
              typeof(int),
              typeof(NumberBox),
              new PropertyMetadata(int.MinValue, OnMinMaxChanged));

      /// <summary>
      /// Максимальное значение
      /// </summary>
      public static readonly DependencyProperty MaximumProperty =
          DependencyProperty.Register(
              nameof(Maximum),
              typeof(int),
              typeof(NumberBox),
              new PropertyMetadata(int.MaxValue, OnMinMaxChanged));

      /// <summary>
      /// Шаг изменения (при клике на кнопки +/-)
      /// </summary>
      public static readonly DependencyProperty SmallChangeProperty =
          DependencyProperty.Register(
              nameof(SmallChange),
              typeof(int),
              typeof(NumberBox),
              new PropertyMetadata(1));

      /// <summary>
      /// Текст подсказки (когда Value пустое или 0)
      /// </summary>
      public static readonly DependencyProperty WatermarkProperty =
          DependencyProperty.Register(
              nameof(Watermark),
              typeof(string),
              typeof(NumberBox),
              new PropertyMetadata(string.Empty));

      /// <summary>
      /// Показывать кнопки +/-
      /// </summary>
      public static readonly DependencyProperty ShowSpinButtonsProperty =
          DependencyProperty.Register(
              nameof(ShowSpinButtons),
              typeof(bool),
              typeof(NumberBox),
              new PropertyMetadata(true));

      #endregion

      #region Properties

      /// <summary>
      /// Текущее значение
      /// </summary>
      public int Value
      {
         get => (int)GetValue(ValueProperty);
         set => SetValue(ValueProperty, value);
      }

      /// <summary>
      /// Минимальное значение
      /// </summary>
      public int Minimum
      {
         get => (int)GetValue(MinimumProperty);
         set => SetValue(MinimumProperty, value);
      }

      /// <summary>
      /// Максимальное значение
      /// </summary>
      public int Maximum
      {
         get => (int)GetValue(MaximumProperty);
         set => SetValue(MaximumProperty, value);
      }

      /// <summary>
      /// Шаг изменения при нажатии кнопок +/-
      /// </summary>
      public int SmallChange
      {
         get => (int)GetValue(SmallChangeProperty);
         set => SetValue(SmallChangeProperty, value);
      }

      /// <summary>
      /// Текст подсказки
      /// </summary>
      public string Watermark
      {
         get => (string)GetValue(WatermarkProperty);
         set => SetValue(WatermarkProperty, value);
      }

      /// <summary>
      /// Показывать кнопки +/-
      /// </summary>
      public bool ShowSpinButtons
      {
         get => (bool)GetValue(ShowSpinButtonsProperty);
         set => SetValue(ShowSpinButtonsProperty, value);
      }

      #endregion

      #region Events

      /// <summary>
      /// Событие изменения значения
      /// </summary>
      public event RoutedPropertyChangedEventHandler<int>? ValueChanged;

      #endregion

      static NumberBox()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(NumberBox),
             new FrameworkPropertyMetadata(typeof(NumberBox)));

         StylesLoader.EnsureStylesLoaded();
      }

      public NumberBox()
      {
         StylesLoader.EnsureStylesLoaded();
      }

      #region Override Methods

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Отписываемся от старых событий
         UnsubscribeEvents();

         // Получаем элементы из template
         _textBox = GetTemplateChild("PART_TextBox") as TextBox;
         _incrementButton = GetTemplateChild("PART_IncrementButton") as Button;
         _decrementButton = GetTemplateChild("PART_DecrementButton") as Button;

         // Подписываемся на события
         SubscribeEvents();

         // Обновляем текст
         UpdateTextBoxValue();
      }

      #endregion

      #region Event Subscription

      private void SubscribeEvents()
      {
         if (_textBox != null)
         {
            _textBox.PreviewTextInput += TextBox_PreviewTextInput;
            _textBox.LostFocus += TextBox_LostFocus;
            _textBox.KeyDown += TextBox_KeyDown;
         }

         if (_incrementButton != null)
            _incrementButton.Click += IncrementButton_Click;

         if (_decrementButton != null)
            _decrementButton.Click += DecrementButton_Click;
      }

      private void UnsubscribeEvents()
      {
         if (_textBox != null)
         {
            _textBox.PreviewTextInput -= TextBox_PreviewTextInput;
            _textBox.LostFocus -= TextBox_LostFocus;
            _textBox.KeyDown -= TextBox_KeyDown;
         }

         if (_incrementButton != null)
            _incrementButton.Click -= IncrementButton_Click;

         if (_decrementButton != null)
            _decrementButton.Click -= DecrementButton_Click;
      }

      #endregion

      #region Event Handlers

      private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
      {
         // Разрешаем только цифры и минус (в начале)
         if (_textBox == null)
            return;

         foreach (char c in e.Text)
         {
            if (!char.IsDigit(c) && c != '-')
            {
               e.Handled = true;
               return;
            }

            // Минус можно вводить только в начале
            if (c == '-' && _textBox.CaretIndex != 0)
            {
               e.Handled = true;
               return;
            }
         }
      }

      private void TextBox_LostFocus(object sender, RoutedEventArgs e)
      {
         // Валидируем и исправляем значение при потере фокуса
         ValidateAndUpdateValue();
      }

      private void TextBox_KeyDown(object sender, KeyEventArgs e)
      {
         if (e.Key == Key.Enter)
         {
            ValidateAndUpdateValue();
            e.Handled = true;
         }
         else if (e.Key == Key.Up)
         {
            Increment();
            e.Handled = true;
         }
         else if (e.Key == Key.Down)
         {
            Decrement();
            e.Handled = true;
         }
      }

      private void IncrementButton_Click(object sender, RoutedEventArgs e)
      {
         Increment();
      }

      private void DecrementButton_Click(object sender, RoutedEventArgs e)
      {
         Decrement();
      }

      #endregion

      #region Property Changed Handlers

      private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is NumberBox numberBox)
         {
            int oldValue = (int)e.OldValue;
            int newValue = (int)e.NewValue;

            numberBox.UpdateTextBoxValue();
            numberBox.OnValueChanged(oldValue, newValue);
         }
      }

      private static object CoerceValue(DependencyObject d, object baseValue)
      {
         if (d is NumberBox numberBox && baseValue is int value)
         {
            // Ограничиваем значение диапазоном Min/Max
            return Math.Max(numberBox.Minimum, Math.Min(numberBox.Maximum, value));
         }

         return baseValue;
      }

      private static void OnMinMaxChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is NumberBox numberBox)
         {
            // Перепроверяем Value после изменения Min/Max
            numberBox.CoerceValue(ValueProperty);
         }
      }

      #endregion

      #region Private Methods

      private void UpdateTextBoxValue()
      {
         if (_textBox != null)
         {
            _textBox.Text = Value.ToString();
         }
      }

      private void ValidateAndUpdateValue()
      {
         if (_textBox == null)
            return;

         string text = _textBox.Text.Trim();

         if (string.IsNullOrEmpty(text))
         {
            // Пустое значение -> устанавливаем Minimum или 0
            Value = Math.Max(0, Minimum);
            return;
         }

         if (int.TryParse(text, out int value))
         {
            // Валидное число -> устанавливаем через свойство (автоматически clamp)
            Value = value;
         }
         else
         {
            // Некорректное значение -> восстанавливаем текущее
            UpdateTextBoxValue();
         }
      }

      private void Increment()
      {
         int newValue = Value + SmallChange;
         if (newValue <= Maximum)
         {
            Value = newValue;
         }
      }

      private void Decrement()
      {
         int newValue = Value - SmallChange;
         if (newValue >= Minimum)
         {
            Value = newValue;
         }
      }

      /// <summary>
      /// Вызывает событие ValueChanged
      /// </summary>
      protected virtual void OnValueChanged(int oldValue, int newValue)
      {
         var args = new RoutedPropertyChangedEventArgs<int>(oldValue, newValue)
         {
            RoutedEvent = ValueChangedEvent
         };

         ValueChanged?.Invoke(this, args);
      }

      /// <summary>
      /// Routed Event для ValueChanged
      /// </summary>
      public static readonly RoutedEvent ValueChangedEvent =
          EventManager.RegisterRoutedEvent(
              nameof(ValueChanged),
              RoutingStrategy.Bubble,
              typeof(RoutedPropertyChangedEventHandler<int>),
              typeof(NumberBox));

      #endregion
   }
}
