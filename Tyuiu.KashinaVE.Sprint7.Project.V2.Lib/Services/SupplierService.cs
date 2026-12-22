
using System;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class SupplierService
    {
        private readonly DataService dataService;

        public SupplierService(DataService dataService)
        {
            this.dataService = dataService
                ?? throw new ArgumentNullException(nameof(dataService));
        }

        public List<Supplier> GetAll()
        {
            return dataService.ReadSuppliers();
        }

        public Supplier GetById(int id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        public List<Supplier> Search(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return GetAll();

            string query = searchText.Trim().ToLowerInvariant();

            return GetAll()
                .Where(x =>
                    x.FullName.ToLowerInvariant().Contains(query) ||
                    x.Address.ToLowerInvariant().Contains(query) ||
                    x.Phone.ToLowerInvariant().Contains(query) ||
                    x.Id.ToString().Contains(query))
                .ToList();
        }

        public void Add(Supplier supplier)
        {
            ValidateSupplier(supplier);

            List<Supplier> suppliers = GetAll();

            if (suppliers.Any(x => x.Id == supplier.Id))
                throw new InvalidOperationException(
                    "Поставщик с таким номером уже существует.");

            suppliers.Add(supplier);
            dataService.SaveSuppliers(suppliers);
        }

        public void Update(Supplier supplier)
        {
            ValidateSupplier(supplier);

            List<Supplier> suppliers = GetAll();
            int index = suppliers.FindIndex(x => x.Id == supplier.Id);

            if (index == -1)
                throw new InvalidOperationException(
                    "Поставщик не найден.");

            suppliers[index] = supplier;
            dataService.SaveSuppliers(suppliers);
        }

        public void Delete(int id)
        {
            List<Supplier> suppliers = GetAll();

            Supplier supplier = suppliers.FirstOrDefault(x => x.Id == id);

            if (supplier == null)
                throw new InvalidOperationException(
                    "Поставщик не найден.");

            bool hasDeliveries = dataService.ReadDeliveries()
                .Any(x => x.SupplierId == id);

            if (hasDeliveries)
                throw new InvalidOperationException(
                    "Нельзя удалить поставщика, у которого есть поставки.");

            suppliers.Remove(supplier);
            dataService.SaveSuppliers(suppliers);
        }

        private void ValidateSupplier(Supplier supplier)
        {
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));

            if (supplier.Id <= 0)
                throw new ArgumentException(
                    "Номер поставщика должен быть положительным.");

            if (string.IsNullOrWhiteSpace(supplier.FullName))
                throw new ArgumentException(
                    "Необходимо указать ФИО поставщика.");

            if (string.IsNullOrWhiteSpace(supplier.Address))
                throw new ArgumentException(
                    "Необходимо указать адрес поставщика.");

            if (string.IsNullOrWhiteSpace(supplier.Phone))
                throw new ArgumentException(
                    "Необходимо указать телефон поставщика.");
        }
    }
}

