using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace FineControls
{
   /// <summary>
   /// Универсальный контрол иерархического списка в стиле DevTools.
   /// Использует плоский список с визуальными отступами вместо рекурсивной структуры.
   /// Поддерживает как ItemsSource binding, так и вложенную XAML-декларацию элементов.
   /// </summary>
   [ContentProperty(nameof(Children))]
   public class HierarchyList : ListBox, IAddChild
   {
      static HierarchyList()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(HierarchyList),
             new FrameworkPropertyMetadata(typeof(HierarchyList)));
      }

      public HierarchyList()
      {
         base.ItemsSource = _internalList;
      }

      #region Dependency Properties

      // ===== DATA BINDING =====

      /// <summary>
      /// Новый ItemsSource для внешних данных (маскирует базовый).
      /// Базовый ItemsSource используется внутри для _internalList.
      /// </summary>
      new public static readonly DependencyProperty ItemsSourceProperty =
          DependencyProperty.Register(
              nameof(ItemsSource),
              typeof(IEnumerable),
              typeof(HierarchyList),
              new PropertyMetadata(null, OnItemsSourceChanged));

      /// <summary>
      /// Новый SelectedItem с автоматическим EnsureVisible.
      /// Работает с элементами из ItemsSource (_sourceList), а не с видимым списком.
      /// </summary>
      new public static readonly DependencyProperty SelectedItemProperty =
          DependencyProperty.Register(
              nameof(SelectedItem),
              typeof(object),
              typeof(HierarchyList),
              new FrameworkPropertyMetadata(
                  null,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                  OnSelectedItemChanged));

      /// <summary>
      /// Новый SelectedIndex для работы с индексами в ItemsSource (_sourceList).
      /// Это индекс в исходной коллекции, а не в видимом списке.
      /// </summary>
      new public static readonly DependencyProperty SelectedIndexProperty =
          DependencyProperty.Register(
              nameof(SelectedIndex),
              typeof(int),
              typeof(HierarchyList),
              new FrameworkPropertyMetadata(
                  -1,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                  OnSelectedIndexChanged));

      public static readonly DependencyProperty HoverItemProperty =
          DependencyProperty.Register(
              nameof(HoverItem),
              typeof(HierarchyNode),
              typeof(HierarchyList),
              new PropertyMetadata(null));

      public static readonly DependencyProperty ShowGlyphProperty =
          DependencyProperty.Register(
              nameof(ShowGlyph),
              typeof(bool),
              typeof(HierarchyList),
              new PropertyMetadata(false));

      public static readonly DependencyProperty ShowAddInformProperty =
          DependencyProperty.Register(
              nameof(ShowAddInform),
              typeof(bool),
              typeof(HierarchyList),
              new PropertyMetadata(false));

      public static readonly DependencyProperty IndentSizeProperty =
          DependencyProperty.Register(
              nameof(IndentSize),
              typeof(double),
              typeof(HierarchyList),
              new PropertyMetadata(16.0));

      public static readonly DependencyProperty RowHeightProperty =
          DependencyProperty.Register(
              nameof(RowHeight),
              typeof(double),
              typeof(HierarchyList),
              new PropertyMetadata(20.0));

      #endregion

      #region Properties

      /// <summary>
      /// Источник данных (внешняя коллекция HierarchyNode).
      /// </summary>
      new public IEnumerable ItemsSource
      {
         get => (IEnumerable)GetValue(ItemsSourceProperty);
         set => SetValue(ItemsSourceProperty, value);
      }

      /// <summary>
      /// Выбранный элемент из ItemsSource (_sourceList) с автоматическим EnsureVisible.
      /// </summary>
      new public object? SelectedItem
      {
         get => GetValue(SelectedItemProperty);
         set => SetValue(SelectedItemProperty, value);
      }

      /// <summary>
      /// Индекс выбранного элемента в ItemsSource (_sourceList).
      /// </summary>
      new public int SelectedIndex
      {
         get => (int)GetValue(SelectedIndexProperty);
         set => SetValue(SelectedIndexProperty, value);
      }

      /// <summary>
      /// Элемент под курсором мыши
      /// </summary>
      public HierarchyNode? HoverItem
      {
         get => (HierarchyNode?)GetValue(HoverItemProperty);
         set => SetValue(HoverItemProperty, value);
      }

      /// <summary>
      /// Показывать ли колонку с иконками (Glyph).
      /// По умолчанию false.
      /// </summary>
      public bool ShowGlyph
      {
         get => (bool)GetValue(ShowGlyphProperty);
         set => SetValue(ShowGlyphProperty, value);
      }

      /// <summary>
      /// Показывать ли колонку с дополнительной информацией (AddInform).
      /// По умолчанию false.
      /// </summary>
      public bool ShowAddInform
      {
         get => (bool)GetValue(ShowAddInformProperty);
         set => SetValue(ShowAddInformProperty, value);
      }

      /// <summary>
      /// Размер отступа для каждого уровня вложенности в пикселях.
      /// По умолчанию 16.
      /// </summary>
      public double IndentSize
      {
         get => (double)GetValue(IndentSizeProperty);
         set => SetValue(IndentSizeProperty, value);
      }

      /// <summary>
      /// Высота строки в пикселях.
      /// По умолчанию 20.
      /// </summary>
      public double RowHeight
      {
         get => (double)GetValue(RowHeightProperty);
         set => SetValue(RowHeightProperty, value);
      }

      /// <summary>
      /// Коллекция root-узлов для XAML-декларации (только для чтения).
      /// Заполняется автоматически через IAddChild при парсинге XAML.
      /// </summary>
      [DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Content)]
      public List<HierarchyNode> Children => _xamlRootNodes;

      #endregion

      #region IAddChild Implementation

      /// <summary>
      /// Добавляет дочерний элемент из XAML-декларации
      /// </summary>
      void IAddChild.AddChild(object value)
      {
         if (value is HierarchyNode node)
         {
            _xamlRootNodes.Add(node);
            // На этот момент node.Children уже полностью заполнены!
         }
         else
         {
            throw new ArgumentException(
                $"HierarchyList can only contain HierarchyNode elements. Got: {value?.GetType().Name}");
         }
      }

      /// <summary>
      /// Добавляет текст (не поддерживается)
      /// </summary>
      void IAddChild.AddText(string text)
      {
         if (!string.IsNullOrWhiteSpace(text))
         {
            throw new NotSupportedException("HierarchyList does not support text content.");
         }
      }

      #endregion

      #region Events

      /// <summary>
      /// Кликнули на AddInform выбранного элемента
      /// </summary>
      public event EventHandler<HierarchyNode>? AddInformClicked;

      #endregion

      #region Override Methods

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();

         // Конвертируем XAML дерево в плоский список (если ItemsSource не установлен)
         if (ItemsSource == null && _xamlRootNodes.Count > 0)
         {
            _sourceList = FlattenTree(_xamlRootNodes, level: 0);
            Refresh();
         }
      }

      #endregion

      #region Public Methods

      /// <summary>
      /// Раскрыть все узлы
      /// </summary>
      public void ExpandAll()
      {
         _internalList.BeginUpdate();
         _internalList.Clear();

         foreach (var node in _sourceList)
            node.IsExpanded = true;

         _internalList.AddRange(_sourceList.Where(n => n.AllowVisible));

         _internalList.EndUpdate();
      }

      /// <summary>
      /// Свернуть все узлы
      /// </summary>
      public void CollapseAll()
      {
         _internalList.BeginUpdate();
         _internalList.Clear();

         for (int i = 0; i < _sourceList.Count; i++)
         {
            var node = _sourceList[i];
            node.IsExpanded = false;

            if (node.Level == 0 && node.AllowVisible)
               _internalList.Add(node);
         }
         _internalList.EndUpdate();
      }

      /// <summary>
      /// Раскрыть конкретный узел
      /// </summary>
      public void ExpandNode(HierarchyNode node)
      {
         if (node == null)
            throw new ArgumentNullException(nameof(node));

         int internalIndex = _internalList.IndexOf(node) + 1;
         int sourceIndex = _sourceList.IndexOf(node) + 1;

         List<HierarchyNode> list = new List<HierarchyNode>();

         _showSourceNodes(ref sourceIndex, node, list);

         node.IsExpanded = list.Count > 0;
         if (node.IsExpanded)
            _internalList.InsertRange(internalIndex, list);
      }

      /// <summary>
      /// Раскрыть все узлы до указанного уровня (включительно)
      /// </summary>
      public void ExpandToLevel(int targetLevel)
      {
         foreach (HierarchyNode node in _sourceList)
            node.IsExpanded = node.Level <= targetLevel && node.AllowVisible;

         _internalList.BeginUpdate();
         _internalList.Clear();

         _showSourceNodes();

         _internalList.EndUpdate();
      }

      /// <summary>
      /// Свернуть конкретный узел
      /// </summary>
      public void CollapseNode(HierarchyNode node)
      {
         if (node == null)
            throw new ArgumentNullException(nameof(node));

         int startIndex = _internalList.IndexOf(node) + 1;
         node.IsExpanded = false;

         int level = node.Level + 1;
         List<HierarchyNode> listToRemove = new List<HierarchyNode>();
         for (int i = startIndex; i < _internalList.Count; i++)
         {
            var child = _internalList[i];
            if (child.Level < level)
               break;
            listToRemove.Add(child);
         }
         if (listToRemove.Count > 0)
            _internalList.RemoveRange(startIndex, listToRemove.Count, listToRemove);
      }

      /// <summary>
      /// Убедиться что узел видим (раскрыть всех родителей и прокрутить к нему)
      /// </summary>
      public void EnsureVisible(HierarchyNode? node)
      {
         if (node == null)
            return;

         // Раскрываем всех родителей
         var parent = node.Parent;
         HierarchyNode? collapsedParent = null;
         while (parent != null)
         {
            if (!parent.IsExpanded)
            {
               parent.IsExpanded = true;
               collapsedParent = parent;
            }
            parent = parent.Parent;
         }

         // Вызываем ExpandNode только для самого верхнего свернутого родителя
         // Он автоматически раскроет всю цепочку вниз
         if (collapsedParent != null)
            ExpandNode(collapsedParent);

         ScrollIntoView(node);
      }

      /// <summary>
      /// Обновить весь список (пересчитать HasChildren и Parent)
      /// </summary>
      public void Refresh()
      {
         _internalList.BeginUpdate();

         _internalList.Clear();
         _showSourceNodes();

         _internalList.EndUpdate();

         // Восстанавливаем selection если был
         if (_selectedItem != null && _internalList.Contains(_selectedItem))
            SetCurrentValue(SelectedItemProperty, _selectedItem);
      }

      #endregion

      #region Internal Methods

      internal void OnNodeToggle(HierarchyNode node)
      {
         if (node != null && node.HasChildren)
         {
            node.IsExpanded = !node.IsExpanded;
            if (node.IsExpanded)
               ExpandNode(node);
            else
               CollapseNode(node);
         }
      }

      internal void OnNodeHoverEnter(HierarchyNode node)
      {
         HoverItem = node;
      }

      internal void OnNodeHoverLeave()
      {
         HoverItem = null;
      }

      internal void OnAddInformClick(HierarchyNode node)
      {
         if (node != null && node == SelectedItem)
         {
            AddInformClicked?.Invoke(this, node);
         }
      }

      #endregion

      #region Override Methods - Events

      protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
      {
         if (e.OriginalSource is FrameworkElement element && element.DataContext is HierarchyNode node)
         {
            if (!node.Enabled)
            {
               e.Handled = true;
               return;
            }
            // Проверяем клик по Expander
            if (element.Name.StartsWith("Expander"))
            {
               // Toggle expand/collapse
               e.Handled = true;
               OnNodeToggle(node);
               return;
            }
            else if (element.Name == "AddInformText")
            {
               OnAddInformClick(node);
            }
         }
         base.OnPreviewMouseLeftButtonDown(e);
      }

      protected override void OnMouseMove(MouseEventArgs e)
      {
         base.OnMouseMove(e);
         if (e.OriginalSource is FrameworkElement element)
         {
            var node = element.DataContext as HierarchyNode;
            if (node != null && node != HoverItem)
            {
               OnNodeHoverEnter(node);
            }
         }
      }

      protected override void OnMouseLeave(MouseEventArgs e)
      {
         OnNodeHoverLeave();
         base.OnMouseLeave(e);
      }

      protected override void OnSelectionChanged(SelectionChangedEventArgs e)
      {
         base.OnSelectionChanged(e);

         // Синхронизируем базовый SelectedItem (из _internalList) → наш SelectedItem (из _sourceList)
         var baseSelected = base.SelectedItem;

         if (baseSelected is HierarchyNode node && _sourceList.Contains(node))
         {
            // Элемент есть в _sourceList, обновляем наш SelectedItem
            if (GetValue(SelectedItemProperty) != node)
            {
               SetCurrentValue(SelectedItemProperty, node);
            }
         }
         else if (baseSelected == null)
         {
            // Сброс selection
            if (GetValue(SelectedItemProperty) != null)
            {
               SetCurrentValue(SelectedItemProperty, null);
            }
         }
      }

      #endregion

      #region Private Methods - Callbacks

      private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is HierarchyList control)
         {
            // Отписываемся от старой коллекции
            if (e.OldValue is INotifyCollectionChanged oldCollection)
               oldCollection.CollectionChanged -= control.CollectionChanged;

            if (e.NewValue != null)
            {
               // ItemsSource установлен - используем его (приоритет выше XAML)
               control._sourceList = (e.NewValue as IList<HierarchyNode>) ?? new List<HierarchyNode>();

               // Подписываемся на новую коллекцию
               if (e.NewValue is INotifyCollectionChanged newCollection)
                  newCollection.CollectionChanged += control.CollectionChanged;

               control.Refresh();
            }
            else if (control._xamlRootNodes.Count > 0)
            {
               // ItemsSource = null, но есть XAML-элементы - конвертируем их
               control._sourceList = FlattenTree(control._xamlRootNodes, level: 0);
               control.Refresh();
            }
         }
      }

      private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is not HierarchyList control)
            return;

         var newValue = e.NewValue;

         if (newValue == null)
         {
            control._selectedItem = null;
            control.SetCurrentValue(ListBox.SelectedItemProperty, null);
            // Обновляем SelectedIndex
            control.SetCurrentValue(SelectedIndexProperty, -1);
            return;
         }

         if (newValue is not HierarchyNode node)
         {
            // Игнорируем попытку установить не-HierarchyNode
            control.SetCurrentValue(ListBox.SelectedItemProperty, null);
            control.SetCurrentValue(SelectedIndexProperty, -1);
            return;
         }

         // Проверяем что узел из нашего _sourceList
         if (!control._sourceList.Contains(node))
         {
            // Узел не из нашей коллекции - игнорируем
            control.SetCurrentValue(ListBox.SelectedItemProperty, null);
            control.SetCurrentValue(SelectedIndexProperty, -1);
            return;
         }

         control._selectedItem = node;

         // Обновляем SelectedIndex (индекс в _sourceList)
         int sourceIndex = control._sourceList.IndexOf(node);
         control.SetCurrentValue(SelectedIndexProperty, sourceIndex);

         // Если узел не видим в _internalList - делаем видимым
         if (!control._internalList.Contains(node))
         {
            control.EnsureVisible(node);
         }

         // Синхронизируем с базовым SelectedItem (для ListBox)
         if (control._internalList.Contains(node))
         {
            control.SetCurrentValue(ListBox.SelectedItemProperty, node);
         }
      }

      private static void OnSelectedIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is not HierarchyList control)
            return;

         if (e.NewValue is not int index)
            return;

         // Работаем с индексами в _sourceList
         if (index >= 0 && index < control._sourceList.Count)
         {
            var node = control._sourceList[index];
            // Устанавливаем через SelectedItem (который вызовет EnsureVisible если нужно)
            control.SetCurrentValue(SelectedItemProperty, node);
         }
         else if (index == -1)
         {
            control.SetCurrentValue(SelectedItemProperty, null);
         }
      }

      private void CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
      {
         Refresh();
      }

      #endregion

      #region Private Methods - Tree Flattening

      /// <summary>
      /// Конвертирует древовидную структуру (из XAML) в плоский список.
      /// Автоматически вычисляет Level для каждого узла.
      /// </summary>
      private static List<HierarchyNode> FlattenTree(IEnumerable<HierarchyNode> nodes, int level)
      {
         var result = new List<HierarchyNode>();

         foreach (var node in nodes)
         {
            // Автоматически устанавливаем Level
            node.Level = level;
            result.Add(node);

            // Рекурсивно добавляем детей
            if (node.Children.Count > 0)
            {
               result.AddRange(FlattenTree(node.Children, level + 1));
            }
         }

         return result;
      }

      #endregion

      #region Private Methods - Display Logic

      private int _showSourceNodes()
      {
         int sourceIndex = 0;
         return _showSourceNodes(ref sourceIndex, null, _internalList);
      }

      private int _showSourceNodes(ref int sourceIndex, HierarchyNode? parent, List<HierarchyNode> result)
      {
         int count = 0;
         int targetLevel = parent != null ? parent.Level + 1 : 0;

         while (sourceIndex < _sourceList.Count)
         {
            var node = _sourceList[sourceIndex];
            if (node.Level < targetLevel)
               break;

            node.Parent = parent;

            sourceIndex++;
            if (node.AllowVisible)
            {
               result.Add(node);
               count++;
            }
            else
            {
               node.IsExpanded = false;
            }

            if (node.IsExpanded)
            {
               int childCount = _showSourceNodes(ref sourceIndex, node, result);
               node.HasChildren = childCount > 0;
            }
            else
            {
               int childCount = _skipSourceNodes(ref sourceIndex, node);
               node.HasChildren = childCount > 0;
            }
         }
         return count;
      }

      private int _skipSourceNodes(ref int sourceIndex, HierarchyNode parent)
      {
         int targetLevel = parent.Level + 1;
         int count = 0;
         while (sourceIndex < _sourceList.Count)
         {
            var node = _sourceList[sourceIndex];

            if (node.Level < targetLevel)
               break;

            node.Parent = parent;

            sourceIndex++;
            if (node.AllowVisible)
               count++;

            node.HasChildren = _skipSourceNodes(ref sourceIndex, node) > 0;
         }
         return count;
      }

      #endregion

      #region Private Fields

      private IList<HierarchyNode> _sourceList = [];
      private readonly BatchObservableCollection<HierarchyNode> _internalList = [];
      private HierarchyNode? _selectedItem;
      private readonly List<HierarchyNode> _xamlRootNodes = [];

      #endregion
   }
}
