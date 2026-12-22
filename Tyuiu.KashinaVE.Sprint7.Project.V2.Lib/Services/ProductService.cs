using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class ProductService
    {
        private readonly DataService dataService;

        public ProductService(DataService dataService)
        {
            this.dataService = dataService;
        }

        public List<Product> GetAll()
        {
            return dataService.ReadProducts();
        }

        public Product GetById(int id)
        {
            return dataService.ReadProducts()
                .FirstOrDefault(p => p.Id == id);
        }

        public List<Product> Search(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return GetAll();

            searchText = searchText.Trim().ToLower();

            return dataService.ReadProducts()
                .Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    p.Category.ToLower().Contains(searchText) ||
                    p.Unit.ToLower().Contains(searchText) ||
                    p.Id.ToString().Contains(searchText))
                .ToList();
        }

        public void Add(Product product)
        {
            ValidateProduct(product);

            var products = dataService.ReadProducts();

            if (products.Any(p => p.Id == product.Id))
                throw new Exception("Товар с таким номером уже существует.");

            products.Add(product);
            dataService.SaveProducts(products);
        }

        public void Update(Product product)
        {
            ValidateProduct(product);

            var products = dataService.ReadProducts();
            var existingProduct = products.FirstOrDefault(p => p.Id == product.Id);

            if (existingProduct == null)
                throw new Exception("Товар не найден.");

            existingProduct.Name = product.Name;
            existingProduct.Category = product.Category;
            existingProduct.Unit = product.Unit;
            existingProduct.PurchasePrice = product.PurchasePrice;
            existingProduct.RetailPrice = product.RetailPrice;

            dataService.SaveProducts(products);
        }

        public void Delete(int id)
        {
            var products = dataService.ReadProducts();
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                throw new Exception("Товар не найден.");

            bool hasStock = dataService.ReadStock()
                .Any(s => s.ProductId == id);

            bool hasDeliveryItems = dataService.ReadDeliveryItems()
                .Any(d => d.ProductId == id);

            bool hasSaleItems = dataService.ReadSaleItems()
                .Any(s => s.ProductId == id);

            if (hasStock || hasDeliveryItems || hasSaleItems)
                throw new Exception("Нельзя удалить товар, который связан со складом, поставками или продажами.");

            products.Remove(product);
            dataService.SaveProducts(products);
        }

        private void ValidateProduct(Product product)
        {
            if (product == null)
                throw new Exception("Товар не задан.");

            if (product.Id <= 0)
                throw new Exception("Номер товара должен быть положительным.");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new Exception("Введите название товара.");

            if (string.IsNullOrWhiteSpace(product.Category))
                throw new Exception("Укажите категорию товара.");

            if (string.IsNullOrWhiteSpace(product.Unit))
                throw new Exception("Укажите единицу измерения.");

            if (product.PurchasePrice < 0)
                throw new Exception("Закупочная цена не может быть отрицательной.");

            if (product.RetailPrice < 0)
                throw new Exception("Розничная цена не может быть отрицательной.");
        }
    }
}

