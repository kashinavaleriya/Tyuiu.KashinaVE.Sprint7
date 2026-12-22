
using System;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class NotificationService
    {
        private readonly DataService dataService;

        public NotificationService(DataService dataService)
        {
            this.dataService = dataService
                ?? throw new ArgumentNullException(nameof(dataService));
        }

        // Товары, остаток которых ниже минимального значения.
        public List<StockItem> GetLowStockNotifications()
        {
            return dataService.ReadStock()
                .Where(s => s.Quantity > 0 &&
                            s.Quantity < s.MinimumQuantity)
                .ToList();
        }

        // Товары, которых полностью нет в наличии.
        public List<StockItem> GetOutOfStockNotifications()
        {
            return dataService.ReadStock()
                .Where(s => s.Quantity == 0)
                .ToList();
        }

        // Партии товаров, срок годности которых истекает
        // в ближайшие три дня.
        public List<DeliveryItem> GetExpiringItems()
        {
            DateTime today = DateTime.Today;
            DateTime limitDate = today.AddDays(3);

            List<int> completedDeliveryIds = dataService.ReadDeliveries()
                .Where(d => d.Status == "Выполнена")
                .Select(d => d.Id)
                .ToList();

            return dataService.ReadDeliveryItems()
                .Where(item =>
                    item.RemainingQuantity > 0 &&
                    item.ExpirationDate.HasValue &&
                    item.ExpirationDate.Value.Date >= today &&
                    item.ExpirationDate.Value.Date <= limitDate &&
                    completedDeliveryIds.Contains(item.DeliveryId))
                .OrderBy(item => item.ExpirationDate)
                .ToList();
        }

        // Общее количество всех активных уведомлений.
        public int GetNotificationsCount()
        {
            return GetLowStockNotifications().Count +
                   GetOutOfStockNotifications().Count +
                   GetExpiringItems().Count;
        }
    }
}

