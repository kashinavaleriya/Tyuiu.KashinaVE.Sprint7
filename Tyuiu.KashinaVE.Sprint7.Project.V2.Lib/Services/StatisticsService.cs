using System;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class StatisticsService
    {
        private readonly DataService dataService;

        public StatisticsService(DataService dataService)
        {
            this.dataService = dataService
                ?? throw new ArgumentNullException(nameof(dataService));
        }

        // --- СТАТИСТИКА ПО МАГАЗИНАМ И ВЛАДЕЛЬЦАМ ---

        public int GetStoresCount() => dataService.ReadStores().Count;

        public int GetOwnersCount() => dataService.ReadOwners().Count;

        public decimal GetTotalOwnersCapital()
        {
            var owners = dataService.ReadOwners();
            return owners.Count == 0 ? 0m : owners.Sum(o => o.Capital);
        }

        public decimal GetAverageOwnersCapital()
        {
            var owners = dataService.ReadOwners();
            return owners.Count == 0 ? 0m : Math.Round(owners.Average(o => o.Capital), 2);
        }

        public decimal GetMinOwnersCapital()
        {
            var owners = dataService.ReadOwners();
            return owners.Count == 0 ? 0m : owners.Min(o => o.Capital);
        }

        public decimal GetMaxOwnersCapital()
        {
            var owners = dataService.ReadOwners();
            return owners.Count == 0 ? 0m : owners.Max(o => o.Capital);
        }

        // --- СТАТИСТИКА ПО ПОСТАВКАМ ---

        public int GetSuppliersCount() => dataService.ReadSuppliers().Count;

        public int GetDeliveriesCount() => dataService.ReadDeliveries().Count;

        // Стоимость каждой поставки (по всем позициям в составе поставки)
        public List<decimal> GetAllDeliveriesCosts()
        {
            var deliveries = dataService.ReadDeliveries();
            var items = dataService.ReadDeliveryItems();

            if (deliveries.Count == 0) return new List<decimal>();

            return deliveries
                .Select(d => items
                    .Where(i => i.DeliveryId == d.Id)
                    .Sum(i => i.Quantity * i.PurchasePrice))
                .ToList();
        }

        public decimal GetTotalDeliveriesCost()
        {
            var costs = GetAllDeliveriesCosts();
            return costs.Count == 0 ? 0m : costs.Sum();
        }

        public decimal GetAverageDeliveryCost()
        {
            var costs = GetAllDeliveriesCosts();
            return costs.Count == 0 ? 0m : Math.Round(costs.Average(), 2);
        }

        public decimal GetMinDeliveryCost()
        {
            var costs = GetAllDeliveriesCosts();
            return costs.Count == 0 ? 0m : costs.Min();
        }

        public decimal GetMaxDeliveryCost()
        {
            var costs = GetAllDeliveriesCosts();
            return costs.Count == 0 ? 0m : costs.Max();
        }

        // Данные для графика: Название магазина. Общая стоимость поставок
        public Dictionary<string, decimal> GetDeliveriesCostByStore()
        {
            var stores = dataService.ReadStores();
            var deliveries = dataService.ReadDeliveries();
            var items = dataService.ReadDeliveryItems();

            var result = new Dictionary<string, decimal>();

            foreach (var store in stores)
            {
                var storeDeliveryIds = deliveries
                    .Where(d => d.StoreId == store.Id)
                    .Select(d => d.Id)
                    .ToHashSet();

                decimal totalCost = items
                    .Where(i => storeDeliveryIds.Contains(i.DeliveryId))
                    .Sum(i => i.Quantity * i.PurchasePrice);

                result[store.Name] = totalCost;
            }

            return result;
        }

        // СТАТИСТИКА ПО ПРОДАЖАМ 

        public int GetSalesCount() => dataService.ReadSales().Count;

        public decimal GetTotalSalesRevenue()
        {
            var sales = dataService.ReadSales();
            return sales.Count == 0 ? 0m : sales.Sum(s => s.TotalAmount);
        }

        public decimal GetAverageSaleAmount()
        {
            var sales = dataService.ReadSales();
            return sales.Count == 0 ? 0m : Math.Round(sales.Average(s => s.TotalAmount), 2);
        }

        // Данные для графика: Название магазина. Общая выручка от продаж
        public Dictionary<string, decimal> GetSalesRevenueByStore()
        {
            var stores = dataService.ReadStores();
            var sales = dataService.ReadSales();

            var result = new Dictionary<string, decimal>();

            foreach (var store in stores)
            {
                decimal revenue = sales
                    .Where(s => s.StoreId == store.Id)
                    .Sum(s => s.TotalAmount);

                result[store.Name] = revenue;
            }

            return result;
        }
    }
}

