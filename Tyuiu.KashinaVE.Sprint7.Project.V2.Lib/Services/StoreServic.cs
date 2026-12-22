using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{

    /// Сервис управления магазинами торговой сети.

    public class StoreService
    {
        private readonly DataService dataService;

        public StoreService(DataService dataService)
        {
            this.dataService = dataService ??
                throw new ArgumentNullException(nameof(dataService));
        }

        public List<Store> GetAll()
        {
            return dataService.ReadStores();
        }

        public Store? GetById(int id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        public List<Store> Search(string searchText)
        {
            List<Store> stores = GetAll();

            if (string.IsNullOrWhiteSpace(searchText))
                return stores;

            string query = searchText.Trim();

            return stores.Where(x =>
                x.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Address.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Phone.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public void Add(Store store)
        {
            ValidateStore(store);

            List<Store> stores = GetAll();

            if (stores.Any(x => x.Id == store.Id))
                throw new InvalidOperationException(
                    "Магазин с таким номером уже существует.");

            if (dataService.ReadOwners().All(x => x.Id != store.OwnerId))
                throw new InvalidOperationException(
                    "Указанный владелец не найден.");

            stores.Add(store);
            dataService.SaveStores(stores);
        }

        public void Update(Store updatedStore)
        {
            ValidateStore(updatedStore);

            List<Store> stores = GetAll();

            int index = stores.FindIndex(x => x.Id == updatedStore.Id);

            if (index < 0)
                throw new InvalidOperationException(
                    "Магазин не найден.");

            if (dataService.ReadOwners().All(x => x.Id != updatedStore.OwnerId))
                throw new InvalidOperationException(
                    "Указанный владелец не найден.");

            stores[index] = updatedStore;

            dataService.SaveStores(stores);
        }

        public void Delete(int id)
        {
            List<Store> stores = GetAll();

            Store? store = stores.FirstOrDefault(x => x.Id == id);

            if (store == null)
                throw new InvalidOperationException(
                    "Магазин не найден.");

            bool hasStock = dataService.ReadStock()
                .Any(x => x.StoreId == id);

            bool hasDeliveries = dataService.ReadDeliveries()
                .Any(x => x.StoreId == id);

            bool hasSales = dataService.ReadSales()
                .Any(x => x.StoreId == id);

            if (hasStock || hasDeliveries || hasSales)
                throw new InvalidOperationException(
                    "Нельзя удалить магазин, с которым связаны складские остатки, поставки или продажи.");

            stores.Remove(store);
            dataService.SaveStores(stores);
        }

        private void ValidateStore(Store store)
        {
            if (store == null)
                throw new ArgumentNullException(nameof(store));

            if (store.Id <= 0)
                throw new ArgumentException(
                    "Номер магазина должен быть положительным.");

            if (string.IsNullOrWhiteSpace(store.Name))
                throw new ArgumentException(
                    "Введите название магазина.");

            if (string.IsNullOrWhiteSpace(store.Address))
                throw new ArgumentException(
                    "Введите адрес магазина.");

            if (string.IsNullOrWhiteSpace(store.Phone))
                throw new ArgumentException(
                    "Введите телефон магазина.");

            if (store.OwnerId <= 0)
                throw new ArgumentException(
                    "Необходимо указать владельца.");
        }
    }
}

