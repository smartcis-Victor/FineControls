using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FineControls
{
   /// <summary>
   /// Расширение ListView с поддержкой пропорциональных колонок через FlexGridViewColumn.
   /// Автоматически пересчитывает ширину колонок при изменении размера контрола.
   /// Последняя колонка, если нет других пропорциональных колонок, автоматически становиться пропорциональной.
   /// </summary>
   /// <example>
   /// <code>
   /// &lt;local:FlexListView&gt;
   ///    &lt;ListView.View&gt;
   ///       &lt;GridView&gt;
   ///          &lt;GridViewColumn Header="ID" Width="60"/&gt;
   ///          &lt;local:FlexGridViewColumn Header="Name" Width="150"/&gt;
   ///          &lt;local:FlexGridViewColumn Header="Value" Width="*"/&gt;
   ///       &lt;/GridView&gt;
   ///    &lt;/ListView.View&gt;
   /// &lt;/local:FlexListView&gt;
   /// </code>
   /// </example>
   public class FlexListView : ListView
   {
      private readonly List<DependencyPropertyDescriptor> _columnWidthDescriptors = [];
      private readonly List<ColumnInfo> _columnsInfo = [];
      private bool _isRecalculating = false;

      static FlexListView()
      {
         StylesLoader.EnsureStylesLoaded();

         DefaultStyleKeyProperty.OverrideMetadata(
             typeof(FlexListView),
             new FrameworkPropertyMetadata(typeof(FlexListView)));

      }

      public FlexListView()
      {
         StylesLoader.EnsureStylesLoaded();

         Loaded += OnLoaded;
      }

      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         // Подписываемся на изменения ширины колонок
         SubscribeToColumnWidthChanges();

         // Первоначальный расчет при загрузке
         RecalculateColumnWidths();
      }

      protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
      {
         base.OnPropertyChanged(e);

         // Если изменился View, переподписываемся на колонки
         if (e.Property == ViewProperty)
         {
            UnsubscribeFromColumnWidthChanges();
            SubscribeToColumnWidthChanges();
            RecalculateColumnWidths();
         }
      }

      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);

         // Пересчитываем ширину колонок при изменении размера
         if (sizeInfo.WidthChanged)
         {
            RecalculateColumnWidths();
         }
      }

      /// <summary>
      /// Подписывается на изменения ширины всех колонок
      /// </summary>
      private void SubscribeToColumnWidthChanges()
      {
         if (View is not GridView gridView)
            return;

         _columnsInfo.Clear();
         bool hasStartColumns = false;
         foreach (GridViewColumn column in gridView.Columns)
         {
            // Подписываемся на изменения базового Width (double) у всех колонок
            var descriptor = DependencyPropertyDescriptor.FromProperty(
                GridViewColumn.WidthProperty,
                typeof(GridViewColumn));

            if (descriptor != null)
            {
               descriptor.AddValueChanged(column, OnColumnWidthChanged);
               _columnWidthDescriptors.Add(descriptor);
            }
            if (column is FlexGridViewColumn flexColumn)
            {
               _columnsInfo.Add(new(column)
               {
                  Stars = flexColumn.Width.IsStar ? flexColumn.Width.Value : double.NaN,
                  Width = flexColumn.Width.IsAbsolute ? flexColumn.Width.Value : double.NaN,
                  MaxWidth = flexColumn.MaxWidth,
                  MinWidth = flexColumn.MinWidth
               });
               if (flexColumn.Width.IsStar)
                  hasStartColumns = true;
            }
            else
            {
               _columnsInfo.Add(new(column) { Width = column.Width });
            }
         }
         if (!hasStartColumns && _columnsInfo.Count > 0) // Если нет звездных колонок, делаем последнюю звездной
         {
            _columnsInfo[^1].Stars = 1.0;
         }
      }

      /// <summary>
      /// Отписывается от изменений ширины колонок
      /// </summary>
      private void UnsubscribeFromColumnWidthChanges()
      {

         if (View is not GridView gridView)
            return;

         _columnsInfo.Clear();

         for (int i = 0; i < _columnWidthDescriptors.Count && i < gridView.Columns.Count; i++)
         {
            _columnWidthDescriptors[i].RemoveValueChanged(gridView.Columns[i], OnColumnWidthChanged);
         }

         _columnWidthDescriptors.Clear();
      }

      /// <summary>
      /// Вызывается при ручном изменении ширины колонки пользователем
      /// </summary>
      private void OnColumnWidthChanged(object? sender, EventArgs e)
      {
         // Пересчитываем только если изменение не от нас самих
         if (!_isRecalculating)
         {
            RecalculateColumnWidths();
         }
      }

      /// <summary>
      /// Пересчитывает ширину всех FlexGridViewColumn с учетом доступного пространства
      /// </summary>
      private void RecalculateColumnWidths()
      {
         if (View is not GridView gridView)
            return;

         double widthForFlex = ActualWidth - GetScrollBarWidth() - GetBorderWidth();
         double flexWidth = 0.0;
         double stars = 0.0;
         GridViewColumn? lastStarColumn = null;
         // Первый проход: анализируем колонки и считаем доступное место
         for (int i = 0; i < _columnsInfo.Count; i++)
         {
            var info = _columnsInfo[i];
            if (!double.IsNaN(info.Width))      // Установлена ширина изначально или поменяна вручную
            {
               if (!double.IsNaN(info.MaxWidth) && info.Width > info.MaxWidth)
               {
                  info.GridViewColumn.Width = info.Width = info.MaxWidth;
               }
               else if (!double.IsNaN(info.MinWidth) && info.Width < info.MinWidth)
               {
                  info.GridViewColumn.Width = info.Width = info.MinWidth;
               }

               if (double.IsNaN(info.Stars))    // Фиксированная ширина - изменять не нужно
                  widthForFlex -= info.Width;
               else                             // Ширина start-колонки рассчитана ранее или установленная вручную
               {
                  lastStarColumn = info.GridViewColumn;
                  flexWidth += info.Width;
               }
            }
            else if (!double.IsNaN(info.Stars)) // Ширина start-колонки еще не рассчитана
            {
               stars += info.Stars;
               lastStarColumn = info.GridViewColumn;
            }
         }
         // Устанавливаем флаг что мы сами меняем ширину
         _isRecalculating = true;
         // Второй проход: распределяем пространство между star-колонками
         // Три режима:
         // 1. widthForFlex < 0 - места нет, MinWidth
         // 2. flexWidth > 0 - есть установленные ширины, распределяем пропорционально
         // 3. stars > 0 - первый расчет, распределяем по звездам (1*, 2*)

         for (int i = 0; i < _columnsInfo.Count; i++)
         {
            var info = _columnsInfo[i];

            if (double.IsNaN(info.Stars))
               continue;

            if (widthForFlex < 0) // Нет места - ставим минимальную ширину
            {
               ((GridViewColumn)info.GridViewColumn).Width = info.Width = info.MinWidth;
            }
            else if (flexWidth > 0) // Распределяем пропорционально рассчитанной или установленной ширине
            {
               double newWidth = widthForFlex / flexWidth * info.Width;
               if (!double.IsNaN(info.MaxWidth) && newWidth > info.MaxWidth)
               {
                  if (info.GridViewColumn != lastStarColumn) // Для последней звёздной колонки не ограничиваем по MaxWidth
                  {
                     newWidth = info.MaxWidth;
                  }
               }
               else if (!double.IsNaN(info.MinWidth) && newWidth < info.MinWidth)
               {
                  newWidth = info.MinWidth;
               }
               widthForFlex -= newWidth;  // Обновляем оставшееся место
               flexWidth -= info.Width;   // Обновляем оставшуюся ширину звездных колонок

               info.GridViewColumn.Width = info.Width = newWidth;
            }
            else if (stars > 0) // Распределяем пропорционально звездам
            {
               double newWidth = widthForFlex / stars * info.Stars;
               if (!double.IsNaN(info.MaxWidth) && newWidth > info.MaxWidth)
               {
                  if (info.GridViewColumn != lastStarColumn) // Для последней звёздной колонки не ограничиваем по MaxWidth
                  {
                     newWidth = info.MaxWidth;
                  }
               }
               else if (!double.IsNaN(info.MinWidth) && newWidth < info.MinWidth)
               {
                  newWidth = info.MinWidth;
               }
               widthForFlex -= newWidth;  // Обновляем оставшееся место
               stars -= info.Stars;       // Обновляем оставшиеся звезды

               info.GridViewColumn.Width = info.Width = newWidth;

            }
         }
         _isRecalculating = false;
      }
      /// <summary>
      /// Определяет ширину вертикального скроллбара если он видим
      /// </summary>
      private double GetScrollBarWidth()
      {
         var scrollViewer = FindVisualChild<ScrollViewer>(this);

         if (scrollViewer?.ComputedVerticalScrollBarVisibility == Visibility.Visible)
         {
            return SystemParameters.VerticalScrollBarWidth;
         }

         return 0;
      }

      /// <summary>
      /// Определяет ширину границ контрола
      /// </summary>
      private double GetBorderWidth()
      {
         return BorderThickness.Left + BorderThickness.Right + Padding.Left + Padding.Right;
      }

      /// <summary>
      /// Находит дочерний элемент визуального дерева по типу
      /// </summary>
      private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
      {
         if (parent == null)
            return null;

         int childCount = VisualTreeHelper.GetChildrenCount(parent);

         for (int i = 0; i < childCount; i++)
         {
            var child = VisualTreeHelper.GetChild(parent, i);

            if (child is T typedChild)
            {
               return typedChild;
            }

            var result = FindVisualChild<T>(child);
            if (result != null)
            {
               return result;
            }
         }

         return null;
      }

      class ColumnInfo
      {
         public GridViewColumn GridViewColumn;
         public double Stars = double.NaN;
         public double Width = double.NaN;
         public double MaxWidth = double.NaN;
         public double MinWidth = 10.0;

         public ColumnInfo(GridViewColumn gridViewColumn)
         {
            GridViewColumn = gridViewColumn;
         }
      }
   }
}