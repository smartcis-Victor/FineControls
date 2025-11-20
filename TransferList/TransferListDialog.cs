using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace FineControls
{
   /// <summary>
   /// Модальный диалог для выбора элементов из списка.
   /// Обёртка над TransferList с кнопками OK/Cancel.
   /// </summary>
   public class TransferListDialog : Window
   {
      private TransferList? _transferList;
      private readonly List<object> _resultItems = new List<object>();

      #region Dependency Properties

      /// <summary>
      /// Источник данных - полный список доступных элементов
      /// </summary>
      public static readonly DependencyProperty AvailableItemsSourceProperty =
          DependencyProperty.Register(
              nameof(AvailableItemsSource),
              typeof(IEnumerable),
              typeof(TransferListDialog),
              new PropertyMetadata(null));

      /// <summary>
      /// Предварительно выбранные элементы (начальное состояние)
      /// </summary>
      public static readonly DependencyProperty InitialSelectedItemsProperty =
          DependencyProperty.Register(
              nameof(InitialSelectedItems),
              typeof(IEnumerable),
              typeof(TransferListDialog),
              new PropertyMetadata(null));

      /// <summary>
      /// Заголовок окна
      /// </summary>
      public static readonly DependencyProperty DialogTitleProperty =
          DependencyProperty.Register(
              nameof(DialogTitle),
              typeof(string),
              typeof(TransferListDialog),
              new PropertyMetadata("Select Items"));

      /// <summary>
      /// Заголовок списка Available
      /// </summary>
      public static readonly DependencyProperty AvailableHeaderProperty =
          DependencyProperty.Register(
              nameof(AvailableHeader),
              typeof(string),
              typeof(TransferListDialog),
              new PropertyMetadata("Available"));

      /// <summary>
      /// Заголовок списка Selected
      /// </summary>
      public static readonly DependencyProperty SelectedHeaderProperty =
          DependencyProperty.Register(
              nameof(SelectedHeader),
              typeof(string),
              typeof(TransferListDialog),
              new PropertyMetadata("Selected"));

      #endregion

      #region Properties

      public IEnumerable AvailableItemsSource
      {
         get => (IEnumerable)GetValue(AvailableItemsSourceProperty);
         set => SetValue(AvailableItemsSourceProperty, value);
      }

      public IEnumerable InitialSelectedItems
      {
         get => (IEnumerable)GetValue(InitialSelectedItemsProperty);
         set => SetValue(InitialSelectedItemsProperty, value);
      }

      public string DialogTitle
      {
         get => (string)GetValue(DialogTitleProperty);
         set => SetValue(DialogTitleProperty, value);
      }

      public string AvailableHeader
      {
         get => (string)GetValue(AvailableHeaderProperty);
         set => SetValue(AvailableHeaderProperty, value);
      }

      public string SelectedHeader
      {
         get => (string)GetValue(SelectedHeaderProperty);
         set => SetValue(SelectedHeaderProperty, value);
      }

      /// <summary>
      /// Результат выбора (доступен после закрытия диалога с DialogResult = true)
      /// </summary>
      public IReadOnlyList<object> ResultItems => _resultItems.AsReadOnly();

      #endregion

      static TransferListDialog()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(TransferListDialog),
             new FrameworkPropertyMetadata(typeof(TransferListDialog)));

         StylesLoader.EnsureStylesLoaded();
      }

      public TransferListDialog()
      {
         StylesLoader.EnsureStylesLoaded();

         // Настройки окна
         WindowStartupLocation = WindowStartupLocation.CenterOwner;
         ShowInTaskbar = false;
         ResizeMode = ResizeMode.CanResize;
         Width = 600;
         Height = 400;
         MinWidth = 500;
         MinHeight = 300;
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         _transferList = GetTemplateChild("PART_TransferList") as TransferList;

         // Кнопка OK
         if (GetTemplateChild("PART_OkButton") is System.Windows.Controls.Button okButton)
         {
            okButton.Click += OkButton_Click;
         }

         // Кнопка Cancel
         if (GetTemplateChild("PART_CancelButton") is System.Windows.Controls.Button cancelButton)
         {
            cancelButton.Click += CancelButton_Click;
         }

         // Инициализация TransferList
         if (_transferList != null)
         {
            _transferList.AvailableItemsSource = AvailableItemsSource;
            _transferList.AvailableHeader = AvailableHeader;
            _transferList.SelectedHeader = SelectedHeader;

            // Установка начальных выбранных элементов
            if (InitialSelectedItems != null)
            {
               var selectedList = new System.Collections.ObjectModel.ObservableCollection<object>();
               foreach (var item in InitialSelectedItems)
               {
                  selectedList.Add(item);
               }
               _transferList.SelectedItems = selectedList;
            }
         }
      }

      private void OkButton_Click(object sender, RoutedEventArgs e)
      {
         // Сохраняем результат
         _resultItems.Clear();
         if (_transferList?.SelectedItems != null)
         {
            foreach (var item in _transferList.SelectedItems)
            {
               _resultItems.Add(item);
            }
         }

         DialogResult = true;
         Close();
      }

      private void CancelButton_Click(object sender, RoutedEventArgs e)
      {
         DialogResult = false;
         Close();
      }

      #region Static Helper Methods

      /// <summary>
      /// Показывает диалог выбора элементов
      /// </summary>
      /// <param name="owner">Владелец окна</param>
      /// <param name="availableItems">Полный список доступных элементов</param>
      /// <param name="initialSelected">Предварительно выбранные элементы (может быть null)</param>
      /// <param name="title">Заголовок окна</param>
      /// <param name="availableHeader">Заголовок списка Available</param>
      /// <param name="selectedHeader">Заголовок списка Selected</param>
      /// <returns>Список выбранных элементов или null если Cancel</returns>
      public static IReadOnlyList<object>? ShowDialog(
         Window? owner,
         IEnumerable availableItems,
         IEnumerable? initialSelected = null,
         string title = "Select Items",
         string availableHeader = "Available",
         string selectedHeader = "Selected")
      {
         var dialog = new TransferListDialog
         {
            Owner = owner,
            DialogTitle = title,
            AvailableItemsSource = availableItems,
            InitialSelectedItems = initialSelected,
            AvailableHeader = availableHeader,
            SelectedHeader = selectedHeader
         };

         bool? result = dialog.ShowDialog();

         return result == true ? dialog.ResultItems : null;
      }

      /// <summary>
      /// Показывает диалог выбора элементов с обобщенным типом
      /// </summary>
      public static IReadOnlyList<T>? ShowDialog<T>(
         Window? owner,
         IEnumerable<T> availableItems,
         IEnumerable<T>? initialSelected = null,
         string title = "Select Items",
         string availableHeader = "Available",
         string selectedHeader = "Selected")
      {
         var result = ShowDialog(
            owner,
            availableItems,
            initialSelected,
            title,
            availableHeader,
            selectedHeader);

         return result?.Cast<T>().ToList();
      }

      #endregion
   }
}
