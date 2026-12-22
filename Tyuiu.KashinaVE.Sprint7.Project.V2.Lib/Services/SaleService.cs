using System;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class SaleService
    {
        private readonly DataService dataService;

        public SaleService(DataService dataService)
        {
            this.dataService = dataService;
        }

        // Получение всех продаж
        public List<Sale> GetAll()
        {
            return dataService.ReadSales();
        }

        // Получение продажи по номеру
        public Sale? GetById(int id)
        {
            return dataService.ReadSales()
                .FirstOrDefault(s => s.Id == id);
        }

        // Получение состава продажи
        public List<SaleItem> GetItems(int saleId)
        {
            return dataService.ReadSaleItems()
                .Where(i => i.SaleId == saleId)
                .ToList();
        }

        // Создание продажи
        public void Add(Sale sale, List<SaleItem> items)
        {
            ValidateSale(sale, items);

            var sales = dataService.ReadSales();

            if (sales.Any(s => s.Id == sale.Id))
                throw new Exception("Продажа с таким номером уже существует.");

            var allItems = dataService.ReadSaleItems();

            foreach (var item in items)
            {
                if (allItems.Any(i => i.Id == item.Id))
                    throw new Exception("Позиция продажи с таким номером уже существует.");

                item.SaleId = sale.Id;
            }

            var stock = dataService.ReadStock();
            var deliveryItems = dataService.ReadDeliveryItems();
            var deliveries = dataService.ReadDeliveries();

            // Проверяем наличие товаров и пригодность партий до списания
            foreach (var item in items)
            {
                if (!HasEnoughStock(sale.StoreId, item.ProductId, item.Quantity))
                    throw new Exception(
                        $"Недостаточно товара с номером {item.ProductId} на складе.");

                var storeProductBatches = deliveryItems
                    .Where(d =>
                        d.ProductId == item.ProductId &&
                        d.RemainingQuantity > 0 &&
                        deliveries.Any(delivery =>
                            delivery.Id == d.DeliveryId &&
                            delivery.StoreId == sale.StoreId &&
                            delivery.Status == "Выполнена"))
                    .ToList();

                // Если товар учитывается по партиям поставок, проверяем наличие непросроченного остатка
                if (storeProductBatches.Count > 0)
                {
                    decimal validBatchQty = storeProductBatches
                        .Where(d => !d.ExpirationDate.HasValue || d.ExpirationDate.Value.Date >= DateTime.Today)
                        .Sum(d => d.RemainingQuantity);

                    if (validBatchQty < item.Quantity)
                        throw new Exception(
                            $"Недостаточно годного (непросроченного) товара с номером {item.ProductId} для продажи.");
                }
            }

            decimal totalAmount = 0;

            foreach (var item in items)
            {
                var product = dataService.ReadProducts()
                    .First(p => p.Id == item.ProductId);

                item.UnitPrice = product.RetailPrice;
                item.LineTotal = item.Quantity * item.UnitPrice;
                item.DeliveryItemId = 0;

                totalAmount += item.LineTotal;

                // Находим складской остаток
                var stockItem = stock.First(s =>
                    s.StoreId == sale.StoreId &&
                    s.ProductId == item.ProductId);

                stockItem.Quantity -= item.Quantity;
                stockItem.UpdatedAt = DateTime.Now;

                // Списываем только непросроченные партии по принципу FEFO
                decimal remainingToWriteOff = item.Quantity;

                var batches = deliveryItems
                    .Where(d =>
                        d.ProductId == item.ProductId &&
                        d.RemainingQuantity > 0 &&
                        (!d.ExpirationDate.HasValue || d.ExpirationDate.Value.Date >= DateTime.Today) &&
                        deliveries.Any(delivery =>
                            delivery.Id == d.DeliveryId &&
                            delivery.StoreId == sale.StoreId &&
                            delivery.Status == "Выполнена"))
                    .OrderBy(d => d.ExpirationDate)
                    .ThenBy(d => d.Id)
                    .ToList();

                foreach (var batch in batches)
                {
                    if (remainingToWriteOff <= 0)
                        break;

                    decimal quantityFromBatch =
                        Math.Min(batch.RemainingQuantity, remainingToWriteOff);

                    batch.RemainingQuantity -= quantityFromBatch;
                    remainingToWriteOff -= quantityFromBatch;

                    if (item.DeliveryItemId == 0)
                        item.DeliveryItemId = batch.Id;
                }

                if (remainingToWriteOff > 0)
                {
                    item.DeliveryItemId = 0;
                }
            }

            sale.TotalAmount = totalAmount;

            sales.Add(sale);
            allItems.AddRange(items);

            dataService.SaveStock(stock);
            dataService.SaveDeliveryItems(deliveryItems);
            dataService.SaveSales(sales);
            dataService.SaveSaleItems(allItems);
        }

        // Проверка наличия товара
        public bool HasEnoughStock(int storeId, int productId, decimal quantity)
        {
            if (quantity <= 0)
                return false;

            var stockItem = dataService.ReadStock()
                .FirstOrDefault(s =>
                    s.StoreId == storeId &&
                    s.ProductId == productId);

            return stockItem != null &&
                   stockItem.Quantity >= quantity;
        }

        // Удаление продажи
        public void Delete(int id)
        {
            var sales = dataService.ReadSales();
            var sale = sales.FirstOrDefault(s => s.Id == id);

            if (sale == null)
                throw new Exception("Продажа не найдена.");

            throw new Exception(
                "Удаление продаж запрещено, так как операция влияет на складские остатки.");
        }

        // Проверка данных продажи
        private void ValidateSale(Sale sale, List<SaleItem> items)
        {
            if (sale == null)
                throw new Exception("Продажа не может быть пустой.");

            if (sale.Id <= 0)
                throw new Exception("Номер продажи должен быть положительным.");

            if (sale.StoreId <= 0)
                throw new Exception("Не указан магазин.");

            if (!dataService.ReadStores()
                .Any(s => s.Id == sale.StoreId))
                throw new Exception("Указанный магазин не найден.");

            if (items == null || items.Count == 0)
                throw new Exception("Добавьте хотя бы один товар в продажу.");

            var products = dataService.ReadProducts();

            foreach (var item in items)
            {
                if (item.Id <= 0)
                    throw new Exception("Номер позиции продажи должен быть положительным.");

                if (item.ProductId <= 0 ||
                    !products.Any(p => p.Id == item.ProductId))
                    throw new Exception("Товар в продаже не найден.");

                if (item.Quantity <= 0)
                    throw new Exception("Количество товара должно быть больше нуля.");
            }
        }
    }
}
