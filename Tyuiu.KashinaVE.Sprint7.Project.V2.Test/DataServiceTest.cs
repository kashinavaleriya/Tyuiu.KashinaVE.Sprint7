
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private string testDirectory = string.Empty;
        private DataService dataService = null!;
        private StoreService storeService = null!;

        [TestInitialize]
        public void Setup()
        {
            testDirectory = Path.Combine(
                Path.GetTempPath(),
                "Sprint7Tests_" + Guid.NewGuid());

            Directory.CreateDirectory(testDirectory);

            dataService = new DataService(testDirectory);
            storeService = new StoreService(dataService);

            dataService.SaveOwners(new[]
            {
                new Owner
                {
                    Id = 1,
                    FullName = "Иванов Иван Иванович",
                    Address = "Тюмень",
                    Phone = "+79990000000",
                    Capital = 1500000m
                }
            });
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(testDirectory))
            {
                Directory.Delete(testDirectory, true);
            }
        }

        private Store CreateStore()
        {
            return new Store
            {
                Id = 1,
                Name = "Магазин Центральный",
                Address = "Тюмень, улица Ленина, 10",
                Phone = "+79991112233",
                OwnerId = 1
            };
        }

        // ТЕСТЫ DATASERVICE

        [TestMethod]
        public void Constructor_CreatesAllCsvFiles()
        {
            string[] files = Directory.GetFiles(
                testDirectory, "*.csv");

            Assert.AreEqual(9, files.Length);
        }

        [TestMethod]
        public void SaveAndReadOwners_ReturnsCorrectData()
        {
            var owner = new Owner
            {
                Id = 2,
                FullName = "Петров Петр Петрович",
                Address = "Тюмень, Центральная улица",
                Phone = "+79990000001",
                Capital = 1500000.50m
            };

            dataService.SaveOwners(new[] { owner });
            var result = dataService.ReadOwners();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(owner.Id, result[0].Id);
            Assert.AreEqual(owner.FullName, result[0].FullName);
            Assert.AreEqual(owner.Address, result[0].Address);
            Assert.AreEqual(owner.Phone, result[0].Phone);
            Assert.AreEqual(owner.Capital, result[0].Capital);
        }

        [TestMethod]
        public void SaveAndReadStores_ReturnsCorrectData()
        {
            var store = CreateStore();

            dataService.SaveStores(new[] { store });
            var result = dataService.ReadStores();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(store.Id, result[0].Id);
            Assert.AreEqual(store.Name, result[0].Name);
            Assert.AreEqual(store.Address, result[0].Address);
            Assert.AreEqual(store.Phone, result[0].Phone);
            Assert.AreEqual(store.OwnerId, result[0].OwnerId);
        }

        [TestMethod]
        public void SaveAndReadProducts_ReturnsCorrectData()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Молоко 3,2%",
                Category = "Молочные продукты",
                Unit = "шт.",
                PurchasePrice = 65.50m,
                RetailPrice = 89.90m
            };

            dataService.SaveProducts(new[] { product });
            var result = dataService.ReadProducts();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(product.Name, result[0].Name);
            Assert.AreEqual(product.Category, result[0].Category);
            Assert.AreEqual(product.PurchasePrice, result[0].PurchasePrice);
            Assert.AreEqual(product.RetailPrice, result[0].RetailPrice);
        }

        [TestMethod]
        public void SaveAndReadDeliveries_ReturnsCorrectData()
        {
            var delivery = new Delivery
            {
                Id = 1,
                Date = new DateTime(2026, 12, 21, 12, 30, 0),
                SupplierId = 2,
                StoreId = 3,
                Status = "Ожидается"
            };

            dataService.SaveDeliveries(new[] { delivery });
            var result = dataService.ReadDeliveries();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(delivery.Id, result[0].Id);
            Assert.AreEqual(delivery.Date, result[0].Date);
            Assert.AreEqual(delivery.SupplierId, result[0].SupplierId);
            Assert.AreEqual(delivery.StoreId, result[0].StoreId);
            Assert.AreEqual(delivery.Status, result[0].Status);
        }

        [TestMethod]
        public void SaveAndReadStock_ReturnsCorrectData()
        {
            var stock = new StockItem
            {
                StoreId = 1,
                ProductId = 2,
                Quantity = 50.5m,
                MinimumQuantity = 10m,
                UpdatedAt = new DateTime(2026, 12, 21)
            };

            dataService.SaveStock(new[] { stock });
            var result = dataService.ReadStock();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(stock.StoreId, result[0].StoreId);
            Assert.AreEqual(stock.ProductId, result[0].ProductId);
            Assert.AreEqual(stock.Quantity, result[0].Quantity);
            Assert.AreEqual(stock.MinimumQuantity, result[0].MinimumQuantity);
        }

        // ТЕСТЫ STORESERVICE

        [TestMethod]
        public void Add_ValidStore_StoreIsSaved()
        {
            storeService.Add(CreateStore());

            var result = storeService.GetAll();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Магазин Центральный", result[0].Name);
        }

        [TestMethod]
        public void Search_ExistingName_ReturnsStore()
        {
            storeService.Add(CreateStore());

            var result = storeService.Search("Центральный");

            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void Update_ValidStore_ChangesData()
        {
            storeService.Add(CreateStore());

            Store updatedStore = CreateStore();
            updatedStore.Name = "Магазин Северный";

            storeService.Update(updatedStore);

            Assert.AreEqual(
                "Магазин Северный",
                storeService.GetById(1)!.Name);
        }

        [TestMethod]
        public void Delete_StoreWithoutLinks_RemovesStore()
        {
            storeService.Add(CreateStore());

            storeService.Delete(1);

            Assert.AreEqual(0, storeService.GetAll().Count);
        }

        [TestMethod]
        public void Add_StoreWithUnknownOwner_ThrowsException()
        {
            Store store = CreateStore();
            store.OwnerId = 99;

            bool exceptionThrown = false;

            try
            {
                storeService.Add(store);
            }
            catch (InvalidOperationException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown);
        }

        // ТЕСТЫ OWNERSERVICE

        [TestMethod]
        public void Add_ValidOwner_OwnerIsSaved()
        {
            Owner owner = new Owner
            {
                Id = 2,
                FullName = "Иванов Иван Иванович",
                Address = "Тюмень",
                Phone = "89990000000",
                Capital = 500000
            };

            OwnerService ownerService =
                new OwnerService(dataService);

            ownerService.Add(owner);

            Assert.AreEqual(2, dataService.ReadOwners().Count);
        }

        [TestMethod]
        public void Search_ExistingOwner_ReturnsOwner()
        {
            OwnerService ownerService =
                new OwnerService(dataService);

            Owner owner = new Owner
            {
                Id = 2,
                FullName = "Тестовый владелец",
                Address = "Тюмень",
                Phone = "89990000002",
                Capital = 300000
            };

            ownerService.Add(owner);

            List<Owner> result =
                ownerService.Search("Тестовый владелец");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Тестовый владелец", result[0].FullName);
        }

        [TestMethod]
        public void Update_ValidOwner_ChangesData()
        {
            OwnerService ownerService =
                new OwnerService(dataService);

            Owner owner = dataService.ReadOwners()[0];
            owner.FullName = "Новое ФИО";

            ownerService.Update(owner);

            Assert.AreEqual(
                "Новое ФИО",
                dataService.ReadOwners()[0].FullName);
        }

        [TestMethod]
        public void Delete_OwnerWithoutStores_RemovesOwner()
        {
            OwnerService ownerService =
                new OwnerService(dataService);

            ownerService.Delete(1);

            Assert.AreEqual(0, dataService.ReadOwners().Count);
        }

        [TestMethod]
        public void Delete_OwnerWithStores_ThrowsException()
        {
            dataService.SaveStores(new List<Store>
            {
                new Store
                {
                    Id = 1,
                    Name = "Тестовый магазин",
                    Address = "Тюмень",
                    Phone = "89990000001",
                    OwnerId = 1
                }
            });

            OwnerService ownerService =
                new OwnerService(dataService);

            bool exceptionThrown = false;

            try
            {
                ownerService.Delete(1);
            }
            catch (InvalidOperationException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown);
        }

        // ТЕСТЫ SUPPLIERSERVICE

        [TestMethod]
        public void Add_ValidSupplier_SupplierIsSaved()
        {
            Supplier supplier = new Supplier
            {
                Id = 2,
                FullName = "Иванов Иван Иванович",
                Address = "Тюмень",
                Phone = "89990000002"
            };

            SupplierService supplierService =
                new SupplierService(dataService);

            supplierService.Add(supplier);

            Assert.AreEqual(1, dataService.ReadSuppliers().Count);
        }

        [TestMethod]
        public void Search_ExistingSupplier_ReturnsSupplier()
        {
            SupplierService supplierService =
                new SupplierService(dataService);

            Supplier supplier = new Supplier
            {
                Id = 2,
                FullName = "Тестовый поставщик",
                Address = "Тюмень",
                Phone = "89990000002"
            };

            supplierService.Add(supplier);

            List<Supplier> result =
                supplierService.Search("Тестовый поставщик");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(
                "Тестовый поставщик",
                result[0].FullName);
        }

        [TestMethod]
        public void Update_ValidSupplier_ChangesData()
        {
            SupplierService supplierService =
                new SupplierService(dataService);

            Supplier supplier = new Supplier
            {
                Id = 2,
                FullName = "Старое название",
                Address = "Тюмень",
                Phone = "89990000002"
            };

            supplierService.Add(supplier);

            supplier.FullName = "Новое название";
            supplierService.Update(supplier);

            Assert.AreEqual(
                "Новое название",
                dataService.ReadSuppliers()
                    .First(x => x.Id == 2).FullName);
        }

        [TestMethod]
        public void Delete_SupplierWithoutDeliveries_RemovesSupplier()
        {
            SupplierService supplierService =
                new SupplierService(dataService);

            supplierService.Add(new Supplier
            {
                Id = 2,
                FullName = "Тестовый поставщик",
                Address = "Тюмень",
                Phone = "89990000002"
            });

            supplierService.Delete(2);

            Assert.AreEqual(0, dataService.ReadSuppliers().Count);
        }

        [TestMethod]
        public void Delete_SupplierWithDeliveries_ThrowsException()
        {
            dataService.SaveSuppliers(new List<Supplier>
            {
                new Supplier
                {
                    Id = 1,
                    FullName = "Тестовый поставщик",
                    Address = "Тюмень",
                    Phone = "89990000001"
                }
            });

            dataService.SaveDeliveries(new List<Delivery>
            {
                new Delivery
                {
                    Id = 1,
                    Date = DateTime.Now,
                    SupplierId = 1,
                    StoreId = 1,
                    Status = "Ожидается"
                }
            });

            SupplierService supplierService =
                new SupplierService(dataService);

            bool exceptionThrown = false;

            try
            {
                supplierService.Delete(1);
            }
            catch (InvalidOperationException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown);
        }
    }
}

