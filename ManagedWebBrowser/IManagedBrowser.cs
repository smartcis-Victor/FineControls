using System;
using System.Threading.Tasks;

namespace FineControls.ManagedWebBrowser
{
   /// <summary>
   /// Интерфейс для взаимодействия HtmlTreeView с браузером (WebView2)
   /// Контрол не зависит от конкретной реализации браузера
   /// </summary>
   public interface IManagedBrowser
   {
      // ============================================
      // Контрол → Браузер (контрол вызывает эти методы)
      // ============================================

      /// <summary>
      /// Получить полное HTML дерево от браузера
      /// </summary>
      /// <returns>JSON строка с деревом в формате JavaScript API</returns>
      Task<string[][]> GetTreeData();

      /// <summary>
      /// Получить поддерево начиная с указанного пути
      /// </summary>
      /// <param name="path">Путь до родительского элемента</param>
      /// <returns>JSON строка с поддеревом</returns>
      Task<string[][]> GetTreeData(int[] path);

      /// <summary>
      /// Подсветить элемент в браузере
      /// Вызывается когда пользователь выбирает узел в дереве
      /// </summary>
      /// <param name="path">Путь до элемента</param>
      /// <param name="tags">Теги для валидации пути</param>
      Task<string[][]?> SetSelectedElement(int[] path,string[] tags);

      /// <summary>
      /// Включить/выключить режим выбора элемента мышью в браузере
      /// true = движение мыши отправляет события в контрол
      /// false = движение мыши не отправляет события
      /// </summary>
      /// <param name="enabled">Включить или выключить режим</param>
      void SetMouseMode(bool enabled);

      /// <summary>
      /// Установить список тегов, содержимое которых нужно пропускать
      /// Например: SCRIPT, STYLE, NOSCRIPT, TEMPLATE
      /// </summary>
      /// <param name="tags">Массив названий тегов (uppercase)</param>
      void SetSkipTags(string[] tags);


      // ============================================
      // Браузер → Контрол (браузер вызывает эти делегаты)
      // ============================================

      /// <summary>
      /// Браузер вызывает когда мышь находится над элементом (hover)
      /// Контрол должен установить этот узел как выбранный
      /// Вызывается только когда режим выбора мышью включен
      /// </summary>
      Action<int[], string[]>? SetSelectedNode { get; set; }

      /// <summary>
      /// Браузер вызывает когда пользователь кликнул элемент (финализация выбора)
      /// Контрол должен выключить режим выбора мышью
      /// Выбранный узел остается выбранным и подсвеченным
      /// </summary>
      Action? NotListenToBrowser { get; set; }
   }
}
