using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace FineControls.ManagedWebBrowser
{

   /// <summary>
   /// Узел HTML дерева для отображения в HtmlTreeView
   /// </summary>
   public class HtmlTreeNode : HierarchyNode
   {
      #region private fields
      private string? _text = null;
      private readonly string _tagName = string.Empty;
      private readonly int _level;
      private readonly HtmlTreeNode? _parentNode;
      private readonly string[] _selfClosing = ["AREA", "BASE", "BR", "COL", "EMBED", "HR", "IMG", "INPUT", "LINK"
                                              , "META", "PARAM", "SOURCE", "TRACK", "WBR"];
      #endregion

      #region Конструкторы
      public HtmlTreeNode()
      {

      }
      public HtmlTreeNode(HtmlTreeNode parentElement, int level, string[] nodeAsArray)
      {
         _parentNode = parentElement;
         parentElement.Children.Add(this);

         _level = level;
         _tagName = string.Intern(nodeAsArray[1].ToUpper());

         for (int i = 2; i < nodeAsArray.Length; i += 2)
            Attributes.Add(new(nodeAsArray[i], nodeAsArray[i + 1]));
      }

      #endregion

      #region override proprties
      public override string Text
      {
         get
         {
            if (_text == null)
            {
               if (ReferenceEquals(_tagName, "3"))                // Node.TEXT_NODE 
                  _text = Attributes.Count > 0 ? Attributes[0].Value : string.Empty;
               else if (ReferenceEquals(_tagName, "4"))           // Node.CDATA_SECTION_NODE
                  _text = @"<!CDATA[[ … ]]>";
               else if (ReferenceEquals(_tagName, "7"))           // Node.PROCESSING_INSTRUCTION_NODE
                  _text = @"<?xml-stylesheet … ?>";
               else if (ReferenceEquals(_tagName, "8"))           // Node.COMMENT_NODE
                  _text = @"<!-- ... -->";
               else if (ReferenceEquals(_tagName, "10"))          // Node.DOCUMENT_TYPE_NODE
                  _text = @"<!DOCTYPE html>";
               else                                               // Node.ELEMENT_NODE
               {
                  var sb = new StringBuilder();
                  sb.Append('<').Append(TagName);

                  // Добавляем id и class если есть (только эти атрибуты в дереве)
                  /*
                  var attributeId = Attributes.Find(a=> string.Equals(a.Key,"id",StringComparison.OrdinalIgnoreCase));
                  if (attributeId!=null)
                     sb.Append($" id=").Append('"').Append(attributeId.Value).Append('"');

                  var attributeClass = Attributes.Find(a => string.Equals(a.Key, "class", StringComparison.OrdinalIgnoreCase));
                  if (attributeClass!=null)
                     sb.Append($" class=").Append('"').Append(attributeClass.Value).Append('"');
                  */
                  // Self-closing теги отображаются с слэшем
                  sb.Append(Array.IndexOf(_selfClosing, _tagName) > -1 ? "/>" : ">");

                  _text = sb.ToString();
               }
            }
            return _text;
         }
      }
      public override int Level => _level;

      #endregion

      #region public specific properties

      /// <summary>
      /// Имя тега для Element узлов (DIV, SPAN, IMG и т.д.)
      /// </summary>
      public string TagName => _tagName;

      /// <summary>
      /// Все атрибуты элемента (id, class, style и т.д.)
      /// </summary>
      public List<HtmlTreeNodeAttribute> Attributes { get; } = [];
      public (int[] Path, string[] Tags) HrmlLink
      {
         get
         {
            string[] tags = new string[_level + 1];
            int[] path = new int[_level + 1];

            var node = this;
            for (int i = _level; i >= 0; i--)
            {
               tags[i] = node.TagName;
               path[i] = node._parentNode!.Children.IndexOf(node);
               node = node._parentNode;
            }
            return (path, tags);
         }
      }

      #endregion

      #region public fields
      public readonly List<HtmlTreeNode> Children = [];
      #endregion

   }
   public class HtmlTreeNodeAttribute(string name, string value)
   {
      public string Name { get; } = name;
      public string Value { get; } = value;
   }
}
