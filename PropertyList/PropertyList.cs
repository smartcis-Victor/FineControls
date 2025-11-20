using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FineControls
{
   /// <summary>
   /// Контрол для отображения списка свойств (key-value пар) в стиле DevTools.
   /// Наследуется от FlexListView для автоматической подгонки ширины колонок.
   /// Поддерживает гибкое связывание через NameMember и ValueMember,
   /// контекстное меню для копирования и hover-подсветку строк.
   /// </summary>
   public class PropertyList : FlexListView
   {
      /// <summary>
      /// Внутренняя коллекция обработанных элементов для отображения
      /// </summary>
      private readonly ObservableCollection<PropertyViewItem> _items = new ObservableCollection<PropertyViewItem>();

      #region Dependency Properties

      /// <summary>
      /// Источник данных - коллекция объектов для отображения
      /// </summary>
      public static readonly DependencyProperty DataSourceProperty =
          DependencyProperty.Register(
              nameof(DataSource),
              typeof(IEnumerable),
              typeof(PropertyList),
              new PropertyMetadata(null, OnDataSourceChanged));

      /// <summary>
      /// Имя свойства источника для отображения в колонке Name (по умолчанию "Name")
      /// </summary>
      public static readonly DependencyProperty NameMemberProperty =
          DependencyProperty.Register(
              nameof(NameMember),
              typeof(string),
              typeof(PropertyList),
              new PropertyMetadata("Name", OnMemberChanged));

      /// <summary>
      /// Имя свойства источника для отображения в колонке Value (по умолчанию "Value")
      /// </summary>
      public static readonly DependencyProperty ValueMemberProperty =
          DependencyProperty.Register(
              nameof(ValueMember),
              typeof(string),
              typeof(PropertyList),
              new PropertyMetadata("Value", OnMemberChanged));

      /// <summary>
      /// Ширина колонки Name в пикселях
      /// </summary>
      public static readonly DependencyProperty NameColumnWidthProperty =
          DependencyProperty.Register(
              nameof(NameColumnWidth),
              typeof(double),
              typeof(PropertyList),
              new PropertyMetadata(150.0));

      /// <summary>
      /// Показывать или скрывать заголовки колонок
      /// </summary>
      public static readonly DependencyProperty ShowHeadersProperty =
          DependencyProperty.Register(
              nameof(ShowHeaders),
              typeof(bool),
              typeof(PropertyList),
              new PropertyMetadata(true));

      /// <summary>
      /// Текст заголовка колонки Name
      /// </summary>
      public static readonly DependencyProperty NameHeaderProperty =
          DependencyProperty.Register(
              nameof(NameHeader),
              typeof(string),
              typeof(PropertyList),
              new PropertyMetadata("Name"));

      /// <summary>
      /// Текст заголовка колонки Value
      /// </summary>
      public static readonly DependencyProperty ValueHeaderProperty =
          DependencyProperty.Register(
              nameof(ValueHeader),
              typeof(string),
              typeof(PropertyList),
              new PropertyMetadata("Value"));

      #endregion

      #region Properties

      /// <summary>
      /// Источник данных
      /// </summary>
      public IEnumerable DataSource
      {
         get => (IEnumerable)GetValue(DataSourceProperty);
         set => SetValue(DataSourceProperty, value);
      }

      /// <summary>
      /// Имя свойства для колонки Name
      /// </summary>
      public string NameMember
      {
         get => (string)GetValue(NameMemberProperty);
         set => SetValue(NameMemberProperty, value);
      }

      /// <summary>
      /// Имя свойства для колонки Value
      /// </summary>
      public string ValueMember
      {
         get => (string)GetValue(ValueMemberProperty);
         set => SetValue(ValueMemberProperty, value);
      }

      /// <summary>
      /// Ширина колонки Name
      /// </summary>
      public double NameColumnWidth
      {
         get => (double)GetValue(NameColumnWidthProperty);
         set => SetValue(NameColumnWidthProperty, value);
      }

      /// <summary>
      /// Показывать заголовки
      /// </summary>
      public bool ShowHeaders
      {
         get => (bool)GetValue(ShowHeadersProperty);
         set => SetValue(ShowHeadersProperty, value);
      }

      /// <summary>
      /// Заголовок колонки Name
      /// </summary>
      public string NameHeader
      {
         get => (string)GetValue(NameHeaderProperty);
         set => SetValue(NameHeaderProperty, value);
      }

      /// <summary>
      /// Заголовок колонки Value
      /// </summary>
      public string ValueHeader
      {
         get => (string)GetValue(ValueHeaderProperty);
         set => SetValue(ValueHeaderProperty, value);
      }

      #endregion

      #region Commands

      /// <summary>
      /// Команда копирования имени свойства
      /// </summary>
      public ICommand CopyNameCommand { get; }

      /// <summary>
      /// Команда копирования значения свойства
      /// </summary>
      public ICommand CopyValueCommand { get; }

      /// <summary>
      /// Команда копирования имени и значения (формат: "name: value")
      /// </summary>
      public ICommand CopyBothCommand { get; }

      #endregion

      static PropertyList()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(PropertyList),
             new FrameworkPropertyMetadata(typeof(PropertyList)));

         StylesLoader.EnsureStylesLoaded();
      }

      public PropertyList()
      {
         StylesLoader.EnsureStylesLoaded();

         // Инициализация команд
         CopyNameCommand = new RelayCommand(ExecuteCopyName);
         CopyValueCommand = new RelayCommand(ExecuteCopyValue);
         CopyBothCommand = new RelayCommand(ExecuteCopyBoth);

         // Устанавливаем ItemsSource на нашу внутреннюю коллекцию
         base.ItemsSource = _items;

         // Устанавливаем себя как DataContext для команд в ContextMenu
         DataContext = this;
      }

      #region Property Changed Handlers

      private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is PropertyList propertyList)
         {
            propertyList.UpdateItems();
         }
      }

      private static void OnMemberChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is PropertyList propertyList)
         {
            propertyList.UpdateItems();
         }
      }

      #endregion

      #region Private Methods

      /// <summary>
      /// Обновляет внутреннюю коллекцию Items на основе DataSource и Members
      /// </summary>
      private void UpdateItems()
      {
         _items.Clear();

         if (DataSource == null)
            return;

         foreach (var item in DataSource)
         {
            if (item == null)
               continue;

            var nameValue = ExtractPropertyValue(item, NameMember);
            var valueValue = ExtractPropertyValue(item, ValueMember);

            _items.Add(new PropertyViewItem
            {
               Name = nameValue,
               Value = valueValue,
               SourceItem = item
            });
         }
      }

      /// <summary>
      /// Извлекает значение свойства из объекта через Reflection
      /// </summary>
      private string ExtractPropertyValue(object source, string propertyName)
      {
         if (source == null || string.IsNullOrEmpty(propertyName))
            return string.Empty;

         try
         {
            var propertyInfo = source.GetType().GetProperty(propertyName);
            if (propertyInfo != null)
            {
               var value = propertyInfo.GetValue(source);
               return value?.ToString() ?? string.Empty;
            }
         }
         catch
         {
            // Свойство не найдено или ошибка доступа
         }

         return string.Empty;
      }

      #endregion

      #region Command Implementations

      /// <summary>
      /// Копирует имя свойства в буфер обмена
      /// </summary>
      private void ExecuteCopyName(object? parameter)
      {
         if (parameter is PropertyViewItem item && !string.IsNullOrEmpty(item.Name))
         {
            try
            {
               Clipboard.SetText(item.Name);
            }
            catch
            {
               // Игнорируем ошибки копирования
            }
         }
      }

      /// <summary>
      /// Копирует значение свойства в буфер обмена
      /// </summary>
      private void ExecuteCopyValue(object? parameter)
      {
         if (parameter is PropertyViewItem item && !string.IsNullOrEmpty(item.Value))
         {
            try
            {
               Clipboard.SetText(item.Value);
            }
            catch
            {
               // Игнорируем ошибки копирования
            }
         }
      }

      /// <summary>
      /// Копирует имя и значение в формате "name: value"
      /// </summary>
      private void ExecuteCopyBoth(object? parameter)
      {
         if (parameter is PropertyViewItem item)
         {
            try
            {
               Clipboard.SetText($"{item.Name}: {item.Value}");
            }
            catch
            {
               // Игнорируем ошибки копирования
            }
         }
      }

      #endregion
   }

   /// <summary>
   /// Внутренний класс для хранения обработанных значений свойств
   /// </summary>
   internal class PropertyViewItem
   {
      /// <summary>Отображаемое имя свойства</summary>
      public string Name { get; set; } = string.Empty;

      /// <summary>Отображаемое значение свойства</summary>
      public string Value { get; set; } = string.Empty;

      /// <summary>Исходный объект (для дополнительных операций)</summary>
      public object? SourceItem { get; set; }
   }

}