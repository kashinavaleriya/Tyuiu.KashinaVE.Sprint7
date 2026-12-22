using System;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class DeliveryService
    {
        private readonly DataService dataService;

        public DeliveryService(DataService dataService)
        {
            this.dataService = dataService;
        }

        // Получение всех поставок
        public List<Delivery> GetAll()
        {
            return dataService.ReadDeliveries();
        }

        // Получение поставки по номеру
        public Delivery? GetById(int id)
        {
            return dataService.ReadDeliveries()
                .FirstOrDefault(d => d.Id == id);
        }

        // Получение состава поставки
        public List<DeliveryItem> GetItems(int deliveryId)
        {
            return dataService.ReadDeliveryItems()
                .Where(i => i.DeliveryId == deliveryId)
                .ToList();
        }

        // Добавление поставки
        public void Add(Delivery delivery, List<DeliveryItem> items)
        {
            ValidateDelivery(delivery, items);

            var deliveries = dataService.ReadDeliveries();

            if (deliveries.Any(d => d.Id == delivery.Id))
                throw new Exception("Поставка с таким номером уже существует.");

            var itemsInFile = dataService.ReadDeliveryItems();

            foreach (var item in items)
            {
                if (itemsInFile.Any(i => i.Id == item.Id))
                    throw new Exception("Позиция поставки с таким номером уже существует.");

                item.DeliveryId = delivery.Id;
                item.RemainingQuantity = 0;
            }

            delivery.Status = "Ожидается";

            deliveries.Add(delivery);
            itemsInFile.AddRange(items);

            dataService.SaveDeliveries(deliveries);
            dataService.SaveDeliveryItems(itemsInFile);
        }

        // Изменение статуса поставки
        public void UpdateStatus(int deliveryId, string newStatus)
        {
            var deliveries = dataService.ReadDeliveries();
            var delivery = deliveries.FirstOrDefault(d => d.Id == deliveryId);

            if (delivery == null)
                throw new Exception("Поставка не найдена.");

            if (newStatus != "Выполнена" &&
                newStatus != "Отменена" &&
                newStatus != "Ожидается")
            {
                throw new Exception("Некорректный статус поставки.");
            }

            if (delivery.Status == "Выполнена")
                throw new Exception("Выполненную поставку нельзя изменить повторно.");

            if (delivery.Status == "Отменена")
                throw new Exception("Отменённую поставку нельзя изменить.");

            if (newStatus == "Выполнена")
            {
                CompleteDelivery(delivery);
            }

            delivery.Status = newStatus;
            dataService.SaveDeliveries(deliveries);
        }

        // Проведение поставки и увеличение складских остатков
        private void CompleteDelivery(Delivery delivery)
        {
            var items = GetItems(delivery.Id);

            if (items.Count == 0)
                throw new Exception("Нельзя выполнить поставку без товаров.");

            if (items.Any(i => i.ExpirationDate.HasValue && i.ExpirationDate.Value.Date < DateTime.Today))
                throw new Exception("Нельзя выполнить поставку: в составе есть товары с истёкшим сроком годности.");

            var stock = dataService.ReadStock();

            foreach (var item in items)
            {
                if (item.Quantity <= 0)
                    throw new Exception("Количество товара должно быть больше нуля.");

                var stockItem = stock.FirstOrDefault(s =>
                    s.StoreId == delivery.StoreId &&
                    s.ProductId == item.ProductId);

                if (stockItem == null)
                {
                    stock.Add(new StockItem
                    {
                        StoreId = delivery.StoreId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        MinimumQuantity = 0,
                        UpdatedAt = DateTime.Now
                    });
                }
                else
                {
                    stockItem.Quantity += item.Quantity;
                    stockItem.UpdatedAt = DateTime.Now;
                }

                item.RemainingQuantity = item.Quantity;
            }

            dataService.SaveStock(stock);

            var allItems = dataService.ReadDeliveryItems();

            foreach (var item in items)
            {
                var savedItem = allItems.First(i => i.Id == item.Id);
                savedItem.RemainingQuantity = item.RemainingQuantity;
            }

            dataService.SaveDeliveryItems(allItems);
        }

        // Удаление поставки
        public void Delete(int id)
        {
            var deliveries = dataService.ReadDeliveries();
            var delivery = deliveries.FirstOrDefault(d => d.Id == id);

            if (delivery == null)
                throw new Exception("Поставка не найдена.");

            if (delivery.Status == "Выполнена")
                throw new Exception("Нельзя удалить выполненную поставку.");

            var items = dataService.ReadDeliveryItems();
            items.RemoveAll(i => i.DeliveryId == id);

            deliveries.Remove(delivery);

            dataService.SaveDeliveryItems(items);
            dataService.SaveDeliveries(deliveries);
        }

        // Проверка данных поставки
        private void ValidateDelivery(
            Delivery delivery,
            List<DeliveryItem> items)
        {
            if (delivery == null)
                throw new Exception("Поставка не может быть пустой.");

            if (delivery.Id <= 0)
                throw new Exception("Номер поставки должен быть положительным.");

            if (delivery.SupplierId <= 0)
                throw new Exception("Не указан поставщик.");

            if (delivery.StoreId <= 0)
                throw new Exception("Не указан магазин.");

            if (items == null || items.Count == 0)
                throw new Exception("Добавьте хотя бы один товар в поставку.");

            if (!dataService.ReadSuppliers()
                .Any(s => s.Id == delivery.SupplierId))
                throw new Exception("Указанный поставщик не найден.");

            if (!dataService.ReadStores()
                .Any(s => s.Id == delivery.StoreId))
                throw new Exception("Указанный магазин не найден.");

            var products = dataService.ReadProducts();

            foreach (var item in items)
            {
                if (item.Id <= 0)
                    throw new Exception("Номер позиции должен быть положительным.");

                if (item.ProductId <= 0 ||
                    !products.Any(p => p.Id == item.ProductId))
                    throw new Exception("Товар в поставке не найден.");

                if (item.Quantity <= 0)
                    throw new Exception("Количество товара должно быть больше нуля.");

                if (item.PurchasePrice < 0)
                    throw new Exception("Закупочная цена не может быть отрицательной.");

                if (item.ExpirationDate.HasValue && item.ExpirationDate.Value.Date < DateTime.Today)
                    throw new Exception("Срок годности товара уже истёк.");
            }
        }
    }
}

