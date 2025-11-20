using System;
using System.Windows;

namespace FineControls
{
    /// <summary>
    /// Автоматическая загрузка стилей контролов
    /// </summary>
    public static class StylesLoader
    {
        private static bool _isLoaded = false;
        private static readonly object _lock = new object();

        /// <summary>
        /// Загружает стили контролов, если они ещё не загружены.
        /// Вставляет словарь в начало MergedDictionaries, чтобы позволить переопределение в App.xaml
        /// </summary>
        public static void EnsureStylesLoaded()
        {
            // Проверяем, что Application уже запущен
            if (Application.Current == null)
            {
                // Приложение ещё не запущено - стили загрузятся позже
                return;
            }

            // Thread-safe загрузка (на случай многопоточности)
            lock (_lock)
            {
                if (_isLoaded) return;

                try
                {
                    var dict = new ResourceDictionary
                    {
                        Source = new Uri("/ControlStyles.xaml", UriKind.Relative)
                    };

                    // ВАЖНО: Вставляем в НАЧАЛО, чтобы пользователь мог переопределить в App.xaml
                    Application.Current.Resources.MergedDictionaries.Insert(0, dict);
                    _isLoaded = true;

                    System.Diagnostics.Debug.WriteLine("✓ EdgeStyleTabs: Базовые стили загружены");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"✗ EdgeStyleTabs: Ошибка загрузки стилей - {ex.Message}");
                    // Не пробрасываем исключение, чтобы не сломать приложение
                }
            }
        }
    }
}
