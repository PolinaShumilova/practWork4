namespace PractWork4Library
{
    // 4. Основной метод FilterAndSort
    public class NotificationService
    {
        public IEnumerable<Notification> FilterAndSort(
            IEnumerable<Notification> notifications,
            NotificationFilterOptions options)
        {
            // Проверка входных параметров
            if (notifications == null)
                throw new ArgumentNullException(nameof(notifications));

            if (options == null)
                throw new ArgumentNullException(nameof(options));

            // Фильтрация
            var filteredNotifications = notifications;

            // Фильтр по статусу прочтения
            if (options.IsRead.HasValue)
            {
                filteredNotifications = filteredNotifications.Where(n => n.IsRead == options.IsRead.Value);
            }

            // Фильтр по типам
            if (options.Types != null && options.Types.Length > 0)
            {
                filteredNotifications = filteredNotifications.Where(n => options.Types.Contains(n.Type));
            }

            // Фильтр по тексту поиска
            if (!string.IsNullOrWhiteSpace(options.SearchText))
            {
                var searchText = options.SearchText.ToLowerInvariant();
                filteredNotifications = filteredNotifications.Where(n =>
                    (n.Title?.ToLowerInvariant().Contains(searchText) ?? false) ||
                    (n.Content?.ToLowerInvariant().Contains(searchText) ?? false));
            }

            // Фильтр по минимальному приоритету
            if (options.MinPriority.HasValue)
            {
                filteredNotifications = filteredNotifications.Where(n => n.Priority >= options.MinPriority.Value);
            }

            // Сортировка
            if (options.SortBy.HasValue)
            {
                switch (options.SortBy.Value)
                {
                    case SortNotificationBy.Date:
                        filteredNotifications = options.Descending ?
                            filteredNotifications.OrderByDescending(n => n.CreatedAt) :
                            filteredNotifications.OrderBy(n => n.CreatedAt);
                        break;

                    case SortNotificationBy.Priority:
                        filteredNotifications = options.Descending ?
                            filteredNotifications.OrderByDescending(n => n.Priority) :
                            filteredNotifications.OrderBy(n => n.Priority);
                        break;

                    case SortNotificationBy.Title:
                        filteredNotifications = options.Descending ?
                            filteredNotifications.OrderByDescending(n => n.Title) :
                            filteredNotifications.OrderBy(n => n.Title);
                        break;
                }
            }

            return filteredNotifications;
        }
    }
}
