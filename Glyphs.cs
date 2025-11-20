namespace FineControls
{
   /// <summary>
   /// Перечисление иконок из Segoe MDL2 Assets.
   /// Используется с GlyphIcon, UIHelper.Glyph и другими компонентами для установки иконок.
   /// </summary>
   /// <remarks>
   /// Полный справочник символов: https://learn.microsoft.com/en-us/windows/apps/design/style/segoe-ui-symbol-font
   /// </remarks>
   /// <example>
   /// <code>
   /// // В XAML с GlyphIcon
   /// &lt;fc:GlyphIcon Glyph="Settings"/&gt;
   /// 
   /// // С UIHelper.Glyph attached property
   /// &lt;local:ActionButton fc:UIHelper.Glyph="Save" Text="Сохранить"/&gt;
   /// 
   /// // В коде
   /// button.Glyph = Glyphs.Home.ToSymbol();
   /// </code>
   /// </example>
   public enum Glyphs
   {
      // ========================================
      // Navigation (Навигация)
      // ========================================

      /// <summary>Стрелка влево (шеврон) ◄ U+E76B</summary>
      ChevronLeft = 0xE76B,

      /// <summary>Стрелка вправо (шеврон) ► U+E76C</summary>
      ChevronRight = 0xE76C,

      /// <summary>Стрелка вверх (шеврон) ▲ U+E70E</summary>
      ChevronUp = 0xE70E,

      /// <summary>Стрелка вниз (шеврон) ▼ U+E70D</summary>
      ChevronDown = 0xE70D,

      /// <summary>Назад (стрелка влево) ← U+E72B</summary>
      Back = 0xE72B,

      /// <summary>Вперёд (стрелка вправо) → U+E72A</summary>
      Forward = 0xE72A,

      /// <summary>Обновить (круговая стрелка) ↻ U+E72C</summary>
      Refresh = 0xE72C,

      /// <summary>Синхронизация (две круговые стрелки) ⟳ U+E777</summary>
      Sync = 0xE777,

      /// <summary>Домой (домик) 🏠 U+E80F</summary>
      Home = 0xE80F,

      // ========================================
      // Window Chrome (Управление окном)
      // ========================================

      /// <summary>Свернуть окно (горизонтальная линия) － U+E921</summary>
      ChromeMinimize = 0xE921,

      /// <summary>Развернуть окно (квадрат) □ U+E922</summary>
      ChromeMaximize = 0xE922,

      /// <summary>Восстановить размер окна (два квадрата) ❐ U+E923</summary>
      ChromeRestore = 0xE923,

      /// <summary>Закрыть окно (крестик) ✕ U+E8BB</summary>
      ChromeClose = 0xE8BB,

      // ========================================
      // Actions (Действия)
      // ========================================

      /// <summary>Добавить (плюс) + U+E710</summary>
      Add = 0xE710,

      /// <summary>Удалить (корзина) 🗑 U+E74D</summary>
      Delete = 0xE74D,

      /// <summary>Сохранить (дискета) 💾 U+E74E</summary>
      Save = 0xE74E,

      /// <summary>Принять/Подтвердить (жирная галочка) ✓ U+E8FB</summary>
      Accept = 0xE8FB,

      /// <summary>Галочка (тонкая) ✓ U+E73E</summary>
      Checkmark = 0xE73E,

      /// <summary>Отмена (крестик в круге) ✕ U+E711</summary>
      Cancel = 0xE711,

      /// <summary>Редактировать (карандаш) ✎ U+E70F</summary>
      Edit = 0xE70F,

      /// <summary>Скачать (стрелка вниз) ⬇ U+E896</summary>
      Download = 0xE896,

      /// <summary>Загрузить (стрелка вверх) ⬆ U+E898</summary>
      Upload = 0xE898,

      // ========================================
      // Media Control (Медиа контроль)
      // ========================================

      /// <summary>Воспроизвести (треугольник вправо) ▶ U+E768</summary>
      Play = 0xE768,

      /// <summary>Остановить (квадрат) ⏹ U+E71A</summary>
      Stop = 0xE71A,

      /// <summary>Пауза (две вертикальные линии) ⏸ U+E769</summary>
      Pause = 0xE769,

      // ========================================
      // Common (Общие символы)
      // ========================================

      /// <summary>Маркированный список (три точки с линиями) • U+E8FD</summary>
      BulletedList = 0xE8FD,

      /// <summary>Глобус/Интернет 🌐 U+E774</summary>
      Globe = 0xE774,

      /// <summary>Настройки (шестерёнка) ⚙ U+E713</summary>
      Settings = 0xE713,

      /// <summary>Поиск (лупа) 🔍 U+E721</summary>
      Find = 0xE721,

      /// <summary>Информация (буква i в круге) ℹ U+E946</summary>
      Info = 0xE946,

      /// <summary>Указатель/Клик (рука с указательным пальцем) 👆 U+E7C9</summary>
      TouchPointer = 0xE7C9,

      /// <summary>Документ/Страница 📄 U+E7C3</summary>
      Page = 0xE7C3,

      /// <summary>Папка 📁 U+E8B7</summary>
      Folder = 0xE8B7,

      /// <summary>Изображение/Фото 🖼️ U+EB9F</summary>
      Photo = 0xEB9F,

      /// <summary>Календарь 📅 U+E787</summary>
      Calendar = 0xE787,

      /// <summary>Почта/Email ✉ U+E715</summary>
      Mail = 0xE715,

      /// <summary>Контакт/Пользователь 👤 U+E77B</summary>
      Contact = 0xE77B,

      /// <summary>Звезда (избранное) ★ U+E734</summary>
      Favorite = 0xE734,

      /// <summary>Закрепить (кнопка) 📌 U+E718</summary>
      Pin = 0xE718,

      /// <summary>Меню (три горизонтальные линии) ☰ U+E700</summary>
      GlobalNavigationButton = 0xE700,

      /// <summary>Ещё (три точки горизонтально) ⋯ U+E712</summary>
      More = 0xE712,

      // ========================================
      // Status (Статусы)
      // ========================================

      /// <summary>Предупреждение (треугольник с восклицательным знаком) ⚠ U+E7BA</summary>
      Warning = 0xE7BA,

      /// <summary>Ошибка (крестик в круге) ❌ U+E783</summary>
      Error = 0xE783,

      /// <summary>Завершено (галочка в круге) ✓ U+E930</summary>
      Completed = 0xE930,

      /// <summary>Заблокировано (перечёркнутый круг) 🚫 U+E733</summary>
      Blocked = 0xE733,

      // ========================================
      // Arrows (Стрелки)
      // ========================================

      /// <summary>Стрелка вверх (прямая) ↑ U+E74A</summary>
      Up = 0xE74A,

      /// <summary>Стрелка вниз (прямая) ↓ U+E74B</summary>
      Down = 0xE74B,

      /// <summary>Стрелка влево (прямая) ← U+E76B</summary>
      Left = 0xE76B,

      /// <summary>Стрелка вправо (прямая) → U+E76C</summary>
      Right = 0xE76C,

      // ========================================
      // Special Actions (Специальные действия)
      // ========================================

      /// <summary>Копировать (два документа) 📋 U+E8C8</summary>
      Copy = 0xE8C8,

      /// <summary>Вырезать (ножницы) ✂ U+E8C6</summary>
      Cut = 0xE8C6,

      /// <summary>Вставить (буфер обмена) 📋 U+E77F</summary>
      Paste = 0xE77F,

      /// <summary>Отменить (стрелка влево изогнутая) ↶ U+E7A7</summary>
      Undo = 0xE7A7,

      /// <summary>Повторить (стрелка вправо изогнутая) ↷ U+E7A6</summary>
      Redo = 0xE7A6,

      /// <summary>Печать (принтер) 🖨 U+E749</summary>
      Print = 0xE749,

      /// <summary>Поделиться (стрелка из квадрата) 📤 U+E72D</summary>
      Share = 0xE72D,

      // ========================================
      // Tree View / Hierarchy (Дерево / Иерархия)
      // ========================================

      /// <summary>Развернуть контент (плюс в квадрате) U+ECCD</summary>
      ExploreContent = 0xECCD,

      /// <summary>Развернуть один элемент (шеврон вправо в круге) U+F164</summary>
      ExploreContentSingle = 0xF164,

      /// <summary>Свернуть контент (минус в квадрате) U+F165</summary>
      CollapseContent = 0xF165,

      /// <summary>Свернуть один элемент (шеврон вниз в круге) U+F166</summary>
      CollapseContentSingle = 0xF166,

      /// <summary>Предпросмотр ссылки (глаз) U+E8A1</summary>
      PreviewLink = 0xE8A1,

      /// <summary>Звезда избранного (закрашенная) ★ U+E734</summary>
      FavoriteStar = 0xE734,

      /// <summary>Показать результаты (список с лупой) U+E8BC</summary>
      ShowResults = 0xE8BC,

      /// <summary>Новая папка (папка с плюсом) 📁+ U+E8F4</summary>
      NewFolder = 0xE8F4,

      /// <summary>Составной чекбокс (квадрат с тире) ☐- U+E73A</summary>
      CheckboxComposite = 0xE73A,

      /// <summary>Чекбокс (пустой квадрат) ☐ U+E739</summary>
      Checkbox = 0xE739,

      /// <summary>Камера 📷 U+E722</summary>
      Camera = 0xE722,

      /// <summary>Видео 📹 U+E714</summary>
      Video = 0xE714,

      /// <summary>Громкость 🔊 U+E767</summary>
      Volume = 0xE767,

      /// <summary>Кольцо статуса ○ U+E91F</summary>
      StatusCircleRing = 0xE91F,

      /// <summary>Код программы две фигурные скобки {}</summary>
      Code = 0xE943,

      /// <summary>Эквалайзер (регуляторы уровня)</summary>
      Equalizer = 0xE9E9,

      /// <summary>Дизайн (треугольник и линейка)</summary>
      Design = 0xEB3C,

   }

   /// <summary>
   /// Методы расширения для перечисления Glyphs
   /// </summary>
   public static class GlyphsExtensions
   {
      /// <summary>
      /// Преобразует значение Glyphs в строковое представление символа (char)
      /// для использования в Text свойствах
      /// </summary>
      /// <param name="glyph">Иконка из перечисления Glyphs</param>
      /// <returns>Строка с одним символом Unicode</returns>
      /// <example>
      /// <code>
      /// string symbol = Glyphs.Home.ToSymbol(); // Возвращает символ домика
      /// textBlock.Text = symbol;
      /// </code>
      /// </example>
      public static string ToSymbol(this Glyphs glyph) => string.Intern(((char)glyph).ToString());
   }
}