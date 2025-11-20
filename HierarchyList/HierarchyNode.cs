using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;

namespace FineControls
{
   /// <summary>
   /// Базовый класс для узла иерархического списка.
   /// Используется в HierarchyList для отображения древовидных структур в плоском списке.
   /// Поддерживает как плоскую структуру (с явным Level), так и вложенную (через Children).
   /// </summary>
   [ContentProperty(nameof(Children))]
   public class HierarchyNode : INotifyPropertyChanged, IAddChild
   {
      #region Основные свойства (можно переопределить или использовать как есть)

      private int _level;
      /// <summary>
      /// Уровень вложенности (0 для root, 1 для детей root, и т.д.).
      /// В плоской структуре задается вручную.
      /// В вложенной структуре вычисляется автоматически при FlattenTree.
      /// </summary>
      public virtual int Level
      {
         get => _level;
         set => Set(ref _level, value);
      }

      private string _text = string.Empty;
      /// <summary>
      /// Основной текст элемента для отображения
      /// </summary>
      public virtual string Text
      {
         get => _text;
         set => Set(ref _text, value);
      }

      private string? _glyph;
      /// <summary>
      /// Иконка элемента (Строка одного символа из Segoe MDL2 Assets).
      /// Используется только если ShowGlyph=true в контроле.
      /// Рекомендуется устанавливать через UIHelper.Glyph attached property.
      /// </summary>
      public virtual string? Glyph
      {
         get => _glyph;
         set => Set(ref _glyph, value);
      }

      public Glyphs? SymbolGlyph
      {
         get => string.IsNullOrEmpty(_glyph) || typeof(Glyphs).IsEnumDefined((int)_glyph[0]) ? null : (Glyphs)(int)_glyph[0];
         set => Glyph = value?.ToSymbol();
      }
      #endregion

      #region Опциональные свойства (virtual, пользователь может переопределить)

      /// <summary>
      /// Дополнительная информация справа от Text.
      /// Например: размер файла, количество детей, атрибуты.
      /// Используется только если ShowAddInform=true в контроле.
      /// </summary>
      public virtual string? AddInform { get; set; } = null;

      /// <summary>
      /// Можно ли взаимодействовать с элементом (выбор, клики).
      /// При false элемент отображается серым и не реагирует на клики.
      /// </summary>
      public virtual bool Enabled => true;

      /// <summary>
      /// Разрешено ли отображать этот элемент (для фильтрации).
      /// При false элемент скрывается из списка независимо от IsExpanded родителей.
      /// </summary>
      public virtual bool AllowVisible { get; set; } = true;

      #endregion

      #region Вложенная структура (для XAML)

      /// <summary>
      /// Коллекция дочерних узлов для вложенной XAML-структуры.
      /// Заполняется автоматически при парсинге XAML через IAddChild.
      /// </summary>
      [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
      public List<HierarchyNode> Children { get; } = new List<HierarchyNode>();

      #endregion

      #region IAddChild Implementation

      /// <summary>
      /// Добавляет дочерний узел при парсинге XAML
      /// </summary>
      void IAddChild.AddChild(object value)
      {
         if (value is HierarchyNode node)
         {
            Children.Add(node);
         }
         else
         {
            throw new System.ArgumentException(
                $"HierarchyNode can only contain HierarchyNode children. Got: {value?.GetType().Name}");
         }
      }

      /// <summary>
      /// Добавляет текст (не поддерживается)
      /// </summary>
      void IAddChild.AddText(string text)
      {
         if (!string.IsNullOrWhiteSpace(text))
         {
            throw new System.NotSupportedException("HierarchyNode does not support text content.");
         }
      }

      #endregion

      #region Служебные свойства (контрол управляет)

      private bool _isExpanded;
      /// <summary>
      /// Раскрыт ли узел. Контрол изменяет это свойство при клике на стрелку.
      /// Определяет видимость дочерних элементов.
      /// </summary>
      public bool IsExpanded
      {
         get => _isExpanded;
         set => Set(ref _isExpanded, value);
      }

      private bool _hasChildren;
      /// <summary>
      /// Есть ли дочерние элементы. Вычисляется контролом автоматически.
      /// Определяет, показывать ли стрелку expand/collapse.
      /// ВАЖНО: Пользователь НЕ должен устанавливать это свойство!
      /// </summary>
      public bool HasChildren
      {
         get => _hasChildren;
         set => Set(ref _hasChildren, value);
      }

      private HierarchyNode? _parent;
      /// <summary>
      /// Родительский узел. Вычисляется контролом автоматически.
      /// ВАЖНО: Пользователь НЕ должен устанавливать это свойство!
      /// </summary>
      public HierarchyNode? Parent { get => _parent; set => _parent = value; }

      #endregion

      #region INotifyPropertyChanged

      public event PropertyChangedEventHandler? PropertyChanged;

      protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
      {
         PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
      }

      protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
      {
         if (Equals(field, value))
            return false;

         field = value;
         OnPropertyChanged(propertyName);
         return true;
      }

      #endregion
   }
}
