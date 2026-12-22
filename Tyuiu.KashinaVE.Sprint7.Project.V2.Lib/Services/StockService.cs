
using System;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class StockService
    {
        private readonly DataService dataService;

        public StockService(DataService dataService)
        {
            this.dataService = dataService;
        }

        // Получение всех складских остатков
        public List<StockItem> GetAll()
        {
            return dataService.ReadStock();
        }

        // Получение остатков конкретного магазина
        public List<StockItem> GetByStore(int storeId)
        {
            return dataService.ReadStock()
                .Where(s => s.StoreId == storeId)
                .ToList();
        }

        // Получение остатков конкретного товара
        public List<StockItem> GetByProduct(int productId)
        {
            return dataService.ReadStock()
                .Where(s => s.ProductId == productId)
                .ToList();
        }

        // Получение остатка конкретного товара в конкретном магазине
        public StockItem? GetByStoreAndProduct(int storeId, int productId)
        {
            return dataService.ReadStock()
                .FirstOrDefault(s =>
                    s.StoreId == storeId &&
                    s.ProductId == productId);
        }

        // Добавление или обновление складского остатка
        public void AddOrUpdate(StockItem stockItem)
        {
            ValidateStockItem(stockItem);

            var stores = dataService.ReadStores();
            var products = dataService.ReadProducts();

            if (!stores.Any(s => s.Id == stockItem.StoreId))
                throw new Exception("Указанный магазин не найден.");

            if (!products.Any(p => p.Id == stockItem.ProductId))
                throw new Exception("Указанный товар не найден.");

            var stock = dataService.ReadStock();

            var existing = stock.FirstOrDefault(s =>
                s.StoreId == stockItem.StoreId &&
                s.ProductId == stockItem.ProductId);

            if (existing == null)
            {
                stock.Add(stockItem);
            }
            else
            {
                existing.Quantity = stockItem.Quantity;
                existing.MinimumQuantity = stockItem.MinimumQuantity;
                existing.UpdatedAt = DateTime.Now;
            }

            dataService.SaveStock(stock);
        }

        // Получение товаров с остатком ниже или равным минимальному
        public List<StockItem> GetLowStock()
        {
            return dataService.ReadStock()
                .Where(s =>
                    s.Quantity > 0 &&
                    s.Quantity <= s.MinimumQuantity)
                .ToList();
        }

        // Получение товаров с нулевым остатком
        public List<StockItem> GetOutOfStock()
        {
            return dataService.ReadStock()
                .Where(s => s.Quantity == 0)
                .ToList();
        }

        // Проверка возможности списания товара
        public bool HasEnoughStock(int storeId, int productId, int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Количество должно быть больше нуля.");

            var stockItem = GetByStoreAndProduct(storeId, productId);

            return stockItem != null &&
                   stockItem.Quantity >= quantity;
        }

        // Проверка складской записи
        private void ValidateStockItem(StockItem stockItem)
        {
            if (stockItem == null)
                throw new Exception("Складская запись не может быть пустой.");

            if (stockItem.StoreId <= 0)
                throw new Exception("Некорректный номер магазина.");

            if (stockItem.ProductId <= 0)
                throw new Exception("Некорректный номер товара.");

            if (stockItem.Quantity < 0)
                throw new Exception("Количество товара не может быть отрицательным.");

            if (stockItem.MinimumQuantity < 0)
                throw new Exception("Минимальное количество не может быть отрицательным.");
        }
    }
}

