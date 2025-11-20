using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FineControls.ManagedWebBrowser
{
   /// <summary>
   /// Контрол для отображения HTML дерева в стиле DevTools
   /// С панелью атрибутов и синхронизацией с браузером через IManagedBrowser
   /// </summary>
   public class HtmlTreeView : Control
   {
      private HtmlTreeToolbar? _toolbar;
      private HierarchyList? _hierarchyList;
      private PropertyList? _propertyList;
      private HtmlTreeNode _root = new(); // Виртуальный корневой узел
      #region Dependency Properties

      public static readonly DependencyProperty SelectedNodeProperty =
          DependencyProperty.Register(
              nameof(SelectedNode),
              typeof(HtmlTreeNode),
              typeof(HtmlTreeView),
              new FrameworkPropertyMetadata(
                  null,
                  FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                  OnSelectedNodeChanged));

      public static readonly DependencyProperty BrowserProperty =
          DependencyProperty.Register(
              nameof(Browser),
              typeof(IManagedBrowser),
              typeof(HtmlTreeView),
              new PropertyMetadata(null, OnBrowserChanged));

      public static readonly DependencyProperty SelectingOnBrowserProperty =
          DependencyProperty.Register(
              nameof(ListenToBrowser),
              typeof(bool),
              typeof(HtmlTreeView),
              new PropertyMetadata(false, OnSelectingOnBrowserChanged));

      public static readonly DependencyProperty ShowAttributesPanelProperty =
          DependencyProperty.Register(
              nameof(ShowAttributesPanel),
              typeof(bool),
              typeof(HtmlTreeView),
              new PropertyMetadata(true));

      public static readonly DependencyProperty AttributesPanelHeightProperty =
          DependencyProperty.Register(
              nameof(AttributesPanelHeight),
              typeof(GridLength),
              typeof(HtmlTreeView),
              new PropertyMetadata(new GridLength(200)));

      public static readonly DependencyProperty MinAttributesPanelHeightProperty =
          DependencyProperty.Register(
              nameof(MinAttributesPanelHeight),
              typeof(double),
              typeof(HtmlTreeView),
              new PropertyMetadata(100.0));

      public static readonly DependencyProperty ToolbarContentProperty =
          DependencyProperty.Register(
              nameof(ToolbarContent),
              typeof(object),
              typeof(HtmlTreeView),
              new PropertyMetadata(null));

      public static readonly DependencyProperty NodesProperty =
          DependencyProperty.Register(
              nameof(Nodes),
              typeof(List<HierarchyNode>),
              typeof(HtmlTreeView),
              new PropertyMetadata(null));

      #endregion

      #region Properties

      /// <summary>
      /// Выбранный узел (подсвечивается в браузере)
      /// </summary>
      public HtmlTreeNode? SelectedNode
      {
         get => (HtmlTreeNode?)GetValue(SelectedNodeProperty);
         set => SetValue(SelectedNodeProperty, value);
      }

      /// <summary>
      /// Браузер для взаимодействия
      /// </summary>
      public IManagedBrowser? Browser
      {
         get => (IManagedBrowser?)GetValue(BrowserProperty);
         set => SetValue(BrowserProperty, value);
      }

      /// <summary>
      /// Режим отслеживания элемента под мышью в браузере
      /// true = слушаем движение мыши в браузере и выбираем соответствующие узлы в списке
      /// false = движение мыши не влияет на список
      /// </summary>
      public bool ListenToBrowser
      {
         get => (bool)GetValue(SelectingOnBrowserProperty);
         set => SetValue(SelectingOnBrowserProperty, value);
      }

      /// <summary>
      /// Список тегов, содержимое которых нужно пропускать
      /// По умолчанию: SCRIPT, STYLE, NOSCRIPT, TEMPLATE
      /// </summary>
      public static readonly string[] DefaultSkipContentTags =
         { "SCRIPT", "STYLE", "NOSCRIPT", "TEMPLATE","PATH","RECT"};

      /// <summary>
      /// Дополнительные теги которые можно скрывать (для пользовательской настройки)
      /// </summary>
      public static readonly string[] OptionalSkipContentTags =
         { "IMG", "SVG", "IFRAME", "CANVAS", "VIDEO", "AUDIO" };

      /// <summary>
      /// Активные теги для пропуска (runtime)
      /// </summary>
      public List<string> SkipContentTags { get; } = [.. DefaultSkipContentTags];

      /// <summary>
      /// Показывать панель атрибутов
      /// </summary>
      public bool ShowAttributesPanel
      {
         get => (bool)GetValue(ShowAttributesPanelProperty);
         set => SetValue(ShowAttributesPanelProperty, value);
      }

      /// <summary>
      /// Высота панели атрибутов
      /// </summary>
      public GridLength AttributesPanelHeight
      {
         get => (GridLength)GetValue(AttributesPanelHeightProperty);
         set => SetValue(AttributesPanelHeightProperty, value);
      }

      /// <summary>
      /// Минимальная высота панели атрибутов
      /// </summary>
      public double MinAttributesPanelHeight
      {
         get => (double)GetValue(MinAttributesPanelHeightProperty);
         set => SetValue(MinAttributesPanelHeightProperty, value);
      }

      /// <summary>
      /// Кастомный контент в тулбаре
      /// </summary>
      public object? ToolbarContent
      {
         get => GetValue(ToolbarContentProperty);
         set => SetValue(ToolbarContentProperty, value);
      }

      /// <summary>
      /// Плоский список узлов для HierarchyList
      /// </summary>
      public BatchObservableCollection<HierarchyNode> Nodes
      {
         get => (BatchObservableCollection<HierarchyNode>)GetValue(NodesProperty);
         private set => SetValue(NodesProperty, value);
      }
      #endregion


      static HtmlTreeView()
      {
         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(HtmlTreeView),
             new FrameworkPropertyMetadata(typeof(HtmlTreeView)));

         StylesLoader.EnsureStylesLoaded();
      }

      public HtmlTreeView()
      {
         StylesLoader.EnsureStylesLoaded();
      }

      #region override methods 
      public override void OnApplyTemplate()
      {
         //base.OnApplyTemplate();

         // Отписываемся от старых событий
         if (_toolbar != null)
         {
            _toolbar.RefreshClicked -= OnRefreshClicked;
            _toolbar.ExpandAllClicked -= OnExpandAllClicked;
            _toolbar.CollapseAllClicked -= OnCollapseAllClicked;
         }


         // Получаем элементы из template
         _toolbar = GetTemplateChild("PART_Toolbar") as HtmlTreeToolbar;
         _hierarchyList = GetTemplateChild("PART_HierarchyList") as HierarchyList;
         _propertyList = GetTemplateChild("PART_PropertyList") as PropertyList;

         // Подписываемся на события
         if (_toolbar != null)
         {
            _toolbar.RefreshClicked += OnRefreshClicked;
            _toolbar.ExpandAllClicked += OnExpandAllClicked;
            _toolbar.CollapseAllClicked += OnCollapseAllClicked;
         }


         Nodes = _nodes;
      }
      #endregion


      #region private static event methods

      private static void OnSelectedNodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is not HtmlTreeView treeView)
            return;

         // Обработка null (сброс selection)
         if (e.NewValue == null)
         {
            if (treeView._propertyList != null)
               treeView._propertyList.DataSource = null;

            return;
         }

         // Обработка нового значения
         if (e.NewValue is HtmlTreeNode newNode)
         {

            // Устанавливаем SelectedNode 
            treeView.SelectedNode = newNode;

            // Обновляем атрибуты в PropertyList
            if (treeView._propertyList != null)
               treeView._propertyList.DataSource = newNode.Attributes;

            // Синхронизация с браузером
            _ = treeView._setSelectedElementInBrowser();
         }
      }
      private static void OnBrowserChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is HtmlTreeView treeView)
         {
            // Отписываемся от старого браузера
            if (e.OldValue is IManagedBrowser oldBrowser)
            {
               oldBrowser.SetSelectedNode = null;
               oldBrowser.NotListenToBrowser = null;
            }

            // Подписываемся на новый браузер
            if (e.NewValue is IManagedBrowser newBrowser)
            {
               newBrowser.SetSelectedNode = treeView.HandleSetSelectedNode;
               newBrowser.NotListenToBrowser = treeView.HandleNotListenToBrowser;

               // Отправляем текущие настройки в браузер
               newBrowser.SetSkipTags(treeView.SkipContentTags.ToArray());
               newBrowser.SetMouseMode(treeView.ListenToBrowser);
            }
         }
      }
      private static void OnSelectingOnBrowserChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is HtmlTreeView treeView && treeView.Browser != null)
         {
            bool enabled = (bool)e.NewValue;
            treeView.Browser.SetMouseMode(enabled);
         }
      }

      #endregion

      #region private event methods

      private void OnRefreshClicked(object? sender, RoutedEventArgs e)
      {
         _ = LoadTreeAsync();
      }

      private void OnExpandAllClicked(object? sender, RoutedEventArgs e)
      {
         _hierarchyList?.ExpandAll();
      }

      private void OnCollapseAllClicked(object? sender, RoutedEventArgs e)
      {
         _hierarchyList?.CollapseAll();
      }

      #endregion

      #region private methods Browser Callbacks (вызывается браузером)

      /// <summary>
      /// Браузер вызывает: установить выбранный узел (при hover мыши)
      /// Если узел не найден, пробуем перезагрузить дерево и найти снова
      /// </summary>
      private void HandleSetSelectedNode(int[] path, string[] tags)
      {
         // Игнорируем если выбирает не веб браузер
         if (!ListenToBrowser)
            return;

         var node = _finalNodeOfPath(path, tags);
         if (node != null)
         {
            SelectedNode = node;
         }
         else
         {
            LoadTreeAsync().Wait();
            SelectedNode = _farthestNodeOfPath(path);
         }
      }

      /// <summary>
      /// Браузер вызывает: выключить режим слушать браузер (при клике)
      /// </summary>
      private void HandleNotListenToBrowser()
      {
         ListenToBrowser = false;
      }

      #endregion


      #region public methods для взаимодействия с тулбаром

      /// <summary>
      /// Загружает дерево из браузера
      /// </summary>
      public async Task LoadTreeAsync()
      {
         if (Browser == null)
         {
            Debug.WriteLine("Browser not set, cannot load tree");
            return;
         }

         string[][] treeData = await Browser.GetTreeData();
         _loadTreeData(treeData);

      }

      /// <summary>
      /// Устанавливает активные теги для пропуска
      /// </summary>
      public void SetSkipContentTags(IEnumerable<string> tags)
      {
         // Уведомляем браузер
         if (Browser != null)
         {
            Browser.SetSkipTags(SkipContentTags.ToArray());
         }
      }

      #endregion



      #region private methods

      /// <summary>
      /// Загружает дерево из браузера
      /// </summary>
      private void _loadTreeData(string[][] treeData)
      {
         if (Browser == null)
         {
            Debug.WriteLine("Browser not set, cannot load tree");
            return;
         }

         _nodes.BeginUpdate();
         _nodes.Clear();
         _root.Children.Clear();


         int maxDepth = 100;
         HtmlTreeNode?[] parentBuffer = new HtmlTreeNode?[maxDepth];
         int[] pathBuffer = new int[maxDepth];
         parentBuffer[0] = _root;
         pathBuffer[0] = -1;

         foreach (var nodeAsArray in treeData)
         {
            int level = int.Parse(nodeAsArray[0]);

            if (level >= maxDepth - 1)
            {
               maxDepth += 100;
               Array.Resize(ref parentBuffer, maxDepth);
               Array.Resize(ref pathBuffer, maxDepth);
            }
            else
               pathBuffer[level]++;

            HtmlTreeNode parentNode = parentBuffer[level]!;

            HtmlTreeNode node = new(parentNode, level, nodeAsArray);
            node.AllowVisible = _nodeVisible(node);

            _nodes.Add(node);

            parentBuffer[level + 1] = node;
            pathBuffer[level + 1] = -1;
         }

         _nodes.EndUpdate();
      }

      private bool _nodeVisible(HtmlTreeNode node)
      {
         if (ReferenceEquals(node.TagName, "3"))  // Node.TEXT_NODE
            return node.Attributes.Count > 0;
         if (ReferenceEquals(node.TagName, "4")   // Node.CDATA_SECTION_NODE
         || ReferenceEquals(node.TagName, "7")    // Node.PROCESSING_INSTRUCTION_NODE
         || ReferenceEquals(node.TagName, "8")    // Node.COMMENT_NODE
         || ReferenceEquals(node.TagName, "10"))  // Node.DOCUMENT_TYPE_NODE
            return false;

         return !SkipContentTags.Contains(node.TagName);
      }

      /// <summary>
      /// Подсвечивает выбранный узел в браузере.
      /// Если обнаружено, что узел отсутствует в дереве браузера, перегружаем дерево заново.
      /// </summary>
      private async Task _setSelectedElementInBrowser()
      {
         if (Browser == null || SelectedNode == null)
            return;

         (int[] path, string[] tags) = SelectedNode.HrmlLink;
         var treeData = await Browser.SetSelectedElement(path, tags);
         if (treeData != null)
         {
            _loadTreeData(treeData);

            SelectedNode = _farthestNodeOfPath(path);
         }
      }


      /// <summary>
      /// Находит узел по его реальному DOM пути
      /// </summary>
      private HtmlTreeNode? _farthestNodeOfPath(int[] path)
      {
         HtmlTreeNode parentElement = _root;
         HtmlTreeNode? node = null;
         for (int level = 0; level < path.Length; level++)
         {
            int index = path[level];
            if (parentElement.Children.Count <= index)
               break;
            parentElement = parentElement.Children[index];
         }
         return node;
      }
      private HtmlTreeNode? _finalNodeOfPath(int[] path, string[] tags)
      {
         HtmlTreeNode parentElement = _root;
         HtmlTreeNode? node = null;
         for (int level = 0; level < path.Length; level++)
         {
            int index = path[level];
            if (parentElement.Children.Count <= index)
               return null;
            node = parentElement.Children[index];
            if (!ReferenceEquals(node.TagName, tags[level]))
               return null;

            parentElement = node;
         }
         return node;

      }

      #endregion


      #region private fields
      private BatchObservableCollection<HierarchyNode> _nodes = [];
      #endregion

   }
}
