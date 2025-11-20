using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FineControls
{
   /// <summary>
   /// Контрол для выбора элементов из списка Available в список Selected.
   /// Классический dual-list layout с кнопками переноса и drag & drop.
   /// Стиль DevTools, автоматическая сортировка Selected по ToString().
   /// </summary>
   public class TransferList : Control
   {
      private ListView? _availableList;
      private ListView? _selectedList;
      private readonly ObservableCollection<object> _availableItems = new ObservableCollection<object>();
      private readonly ObservableCollection<object> _selectedItems = new ObservableCollection<object>();

      #region Dependency Properties

      /// <summary>
      /// Источник данных - полный список доступных элементов
      /// </summary>
      public static readonly DependencyProperty AvailableItemsSourceProperty =
          DependencyProperty.Register(
              nameof(AvailableItemsSource),
              typeof(IEnumerable),
              typeof(TransferList),
              new PropertyMetadata(null, OnAvailableItemsSourceChanged));

      /// <summary>
      /// Выбранные элементы (двустороннее связывание)
      /// </summary>
      public static readonly DependencyProperty SelectedItemsProperty =
          DependencyProperty.Register(
              nameof(SelectedItems),
              typeof(IList),
              typeof(TransferList),
              new FrameworkPropertyMetadata(
                  null,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                  OnSelectedItemsChanged));

      /// <summary>
      /// Заголовок списка Available
      /// </summary>
      public static readonly DependencyProperty AvailableHeaderProperty =
          DependencyProperty.Register(
              nameof(AvailableHeader),
              typeof(string),
              typeof(TransferList),
              new PropertyMetadata("Available"));

      /// <summary>
      /// Заголовок списка Selected
      /// </summary>
      public static readonly DependencyProperty SelectedHeaderProperty =
          DependencyProperty.Register(
              nameof(SelectedHeader),
              typeof(string),
              typeof(TransferList),
              new PropertyMetadata("Selected"));

      /// <summary>
      /// Автоматически сортировать Selected по ToString()
      /// </summary>
      public static readonly DependencyProperty AutoSortProperty =
          DependencyProperty.Register(
              nameof(AutoSort),
              typeof(bool),
              typeof(TransferList),
              new PropertyMetadata(true));

      /// <summary>
      /// Разрешить Drag & Drop между списками
      /// </summary>
      public static readonly DependencyProperty AllowDragDropProperty =
          DependencyProperty.Register(
              nameof(AllowDragDrop),
              typeof(bool),
              typeof(TransferList),
              new PropertyMetadata(true));

      #endregion

      #region Properties

      public IEnumerable AvailableItemsSource
      {
         get => (IEnumerable)GetValue(AvailableItemsSourceProperty);
         set => SetValue(AvailableItemsSourceProperty, value);
      }

      public IList SelectedItems
      {
         get => (IList)GetValue(SelectedItemsProperty);
         set => SetValue(SelectedItemsProperty, value);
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

      public bool AutoSort
      {
         get => (bool)GetValue(AutoSortProperty);
         set => SetValue(AutoSortProperty, value);
      }

      public bool AllowDragDrop
      {
         get => (bool)GetValue(AllowDragDropProperty);
         set => SetValue(AllowDragDropProperty, value);
      }

      #endregion

      #region Commands

      public ICommand AddSelectedCommand { get; }
      public ICommand AddAllCommand { get; }
      public ICommand RemoveSelectedCommand { get; }
      public ICommand RemoveAllCommand { get; }

      #endregion

      static TransferList()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(TransferList),
             new FrameworkPropertyMetadata(typeof(TransferList)));

         StylesLoader.EnsureStylesLoaded();
      }

      public TransferList()
      {
         StylesLoader.EnsureStylesLoaded();

         // Инициализация команд
         AddSelectedCommand = new RelayCommand(_ => AddSelected(), _ => CanAddSelected());
         AddAllCommand = new RelayCommand(_ => AddAll(), _ => CanAddAll());
         RemoveSelectedCommand = new RelayCommand(_ => RemoveSelected(), _ => CanRemoveSelected());
         RemoveAllCommand = new RelayCommand(_ => RemoveAll(), _ => CanRemoveAll());

         // Подписка на изменения внутренних коллекций для обновления состояния команд
         _availableItems.CollectionChanged += (s, e) => CommandManager.InvalidateRequerySuggested();
         _selectedItems.CollectionChanged += (s, e) => CommandManager.InvalidateRequerySuggested();
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         _availableList = GetTemplateChild("PART_AvailableList") as ListView;
         _selectedList = GetTemplateChild("PART_SelectedList") as ListView;

         if (_availableList != null)
         {
            _availableList.ItemsSource = _availableItems;
            _availableList.SelectionMode = SelectionMode.Extended;

            if (AllowDragDrop)
            {
               _availableList.PreviewMouseLeftButtonDown += AvailableList_PreviewMouseLeftButtonDown;
               _availableList.Drop += AvailableList_Drop;
               _availableList.DragOver += List_DragOver;
            }

            // Двойной клик = добавить
            _availableList.MouseDoubleClick += (s, e) => AddSelected();
         }

         if (_selectedList != null)
         {
            _selectedList.ItemsSource = _selectedItems;
            _selectedList.SelectionMode = SelectionMode.Extended;

            if (AllowDragDrop)
            {
               _selectedList.PreviewMouseLeftButtonDown += SelectedList_PreviewMouseLeftButtonDown;
               _selectedList.Drop += SelectedList_Drop;
               _selectedList.DragOver += List_DragOver;
            }

            // Двойной клик = удалить
            _selectedList.MouseDoubleClick += (s, e) => RemoveSelected();
         }

         // Инициализация данных
         RefreshAvailableList();
      }

      #region Property Changed Handlers

      private static void OnAvailableItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is TransferList control)
         {
            control.RefreshAvailableList();
         }
      }

      private static void OnSelectedItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is TransferList control)
         {
            // Отписываемся от старой коллекции
            if (e.OldValue is INotifyCollectionChanged oldCollection)
            {
               oldCollection.CollectionChanged -= control.ExternalSelectedItems_CollectionChanged;
            }

            // Подписываемся на новую коллекцию
            if (e.NewValue is INotifyCollectionChanged newCollection)
            {
               newCollection.CollectionChanged += control.ExternalSelectedItems_CollectionChanged;
            }

            control.SyncFromExternalSelectedItems();
         }
      }

      private void ExternalSelectedItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
      {
         SyncFromExternalSelectedItems();
      }

      #endregion

      #region Command Implementations

      private bool CanAddSelected()
      {
         return _availableList != null && _availableList.SelectedItems.Count > 0;
      }

      private void AddSelected()
      {
         if (_availableList == null) return;

         var itemsToAdd = _availableList.SelectedItems.Cast<object>().ToList();
         foreach (var item in itemsToAdd)
         {
            MoveToSelected(item);
         }
      }

      private bool CanAddAll()
      {
         return _availableItems.Count > 0;
      }

      private void AddAll()
      {
         var itemsToAdd = _availableItems.ToList();
         foreach (var item in itemsToAdd)
         {
            MoveToSelected(item);
         }
      }

      private bool CanRemoveSelected()
      {
         return _selectedList != null && _selectedList.SelectedItems.Count > 0;
      }

      private void RemoveSelected()
      {
         if (_selectedList == null) return;

         var itemsToRemove = _selectedList.SelectedItems.Cast<object>().ToList();
         foreach (var item in itemsToRemove)
         {
            MoveToAvailable(item);
         }
      }

      private bool CanRemoveAll()
      {
         return _selectedItems.Count > 0;
      }

      private void RemoveAll()
      {
         var itemsToRemove = _selectedItems.ToList();
         foreach (var item in itemsToRemove)
         {
            MoveToAvailable(item);
         }
      }

      #endregion

      #region Drag & Drop

      private object? _draggedItem;

      private void AvailableList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
      {
         if (_availableList == null) return;

         var item = GetItemFromPoint(_availableList, e.GetPosition(_availableList));
         if (item != null)
         {
            _draggedItem = item;
            DragDrop.DoDragDrop(_availableList, item, DragDropEffects.Move);
            _draggedItem = null;
         }
      }

      private void SelectedList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
      {
         if (_selectedList == null) return;

         var item = GetItemFromPoint(_selectedList, e.GetPosition(_selectedList));
         if (item != null)
         {
            _draggedItem = item;
            DragDrop.DoDragDrop(_selectedList, item, DragDropEffects.Move);
            _draggedItem = null;
         }
      }

      private void AvailableList_Drop(object sender, DragEventArgs e)
      {
         if (e.Data.GetDataPresent(typeof(object)))
         {
            var item = e.Data.GetData(typeof(object));
            if (item != null && _selectedItems.Contains(item))
            {
               MoveToAvailable(item);
            }
         }
      }

      private void SelectedList_Drop(object sender, DragEventArgs e)
      {
         if (e.Data.GetDataPresent(typeof(object)))
         {
            var item = e.Data.GetData(typeof(object));
            if (item != null && _availableItems.Contains(item))
            {
               MoveToSelected(item);
            }
         }
      }

      private void List_DragOver(object sender, DragEventArgs e)
      {
         e.Effects = DragDropEffects.Move;
         e.Handled = true;
      }

      private object? GetItemFromPoint(ListView listView, Point point)
      {
         var element = listView.InputHitTest(point) as UIElement;
         while (element != null && element != listView)
         {
            if (element is ListViewItem item)
            {
               return item.Content;
            }
            element = System.Windows.Media.VisualTreeHelper.GetParent(element) as UIElement;
         }
         return null;
      }

      #endregion

      #region Core Logic

      private void MoveToSelected(object item)
      {
         if (!_availableItems.Contains(item)) return;

         _availableItems.Remove(item);
         
         if (AutoSort)
         {
            // Найти позицию для вставки (бинарный поиск)
            int index = FindInsertIndex(item);
            _selectedItems.Insert(index, item);
         }
         else
         {
            _selectedItems.Add(item);
         }

         SyncToExternalSelectedItems();
      }

      private void MoveToAvailable(object item)
      {
         if (!_selectedItems.Contains(item)) return;

         _selectedItems.Remove(item);
         _availableItems.Add(item);

         SyncToExternalSelectedItems();
      }

      private int FindInsertIndex(object item)
      {
         string itemStr = item.ToString() ?? string.Empty;

         for (int i = 0; i < _selectedItems.Count; i++)
         {
            string currentStr = _selectedItems[i].ToString() ?? string.Empty;
            if (string.Compare(itemStr, currentStr, StringComparison.OrdinalIgnoreCase) < 0)
            {
               return i;
            }
         }

         return _selectedItems.Count;
      }

      private void RefreshAvailableList()
      {
         _availableItems.Clear();

         if (AvailableItemsSource == null) return;

         var selectedSet = new HashSet<object>(_selectedItems);

         foreach (var item in AvailableItemsSource)
         {
            if (!selectedSet.Contains(item))
            {
               _availableItems.Add(item);
            }
         }
      }

      private void SyncFromExternalSelectedItems()
      {
         if (SelectedItems == null) return;

         _selectedItems.Clear();

         foreach (var item in SelectedItems)
         {
            _selectedItems.Add(item);
         }

         if (AutoSort)
         {
            SortSelectedItems();
         }

         RefreshAvailableList();
      }

      private void SyncToExternalSelectedItems()
      {
         if (SelectedItems == null) return;

         // Отключаем обработчик на время синхронизации
         if (SelectedItems is INotifyCollectionChanged collection)
         {
            collection.CollectionChanged -= ExternalSelectedItems_CollectionChanged;
         }

         SelectedItems.Clear();
         foreach (var item in _selectedItems)
         {
            SelectedItems.Add(item);
         }

         // Включаем обратно
         if (SelectedItems is INotifyCollectionChanged collection2)
         {
            collection2.CollectionChanged += ExternalSelectedItems_CollectionChanged;
         }
      }

      private void SortSelectedItems()
      {
         var sorted = _selectedItems.OrderBy(x => x.ToString(), StringComparer.OrdinalIgnoreCase).ToList();
         _selectedItems.Clear();
         foreach (var item in sorted)
         {
            _selectedItems.Add(item);
         }
      }

      #endregion
   }
}
