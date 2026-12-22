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
        private ProductService productService = null!;
        private StockService stockService = null!;
        private DeliveryService deliveryService = null!;
        private SaleService saleService = null!;
        private NotificationService notificationService = null!;
        private StatisticsService statisticsService = null!;

        [TestInitialize]
        public void Setup()
        {
            testDirectory = Path.Combine(Path.GetTempPath(), "Sprint7Tests_" + Guid.NewGuid());
            Directory.CreateDirectory(testDirectory);

            dataService = new DataService(testDirectory);
            storeService = new StoreService(dataService);
            productService = new ProductService(dataService);
            stockService = new StockService(dataService);
            deliveryService = new DeliveryService(dataService);
            saleService = new SaleService(dataService);
            notificationService = new NotificationService(dataService);
            statisticsService = new StatisticsService(dataService);

            dataService.SaveOwners(new[]
            {
                new Owner
                {
                    Id = 1, FullName = "Иванов Иван Иванович",
                    Address = "Тюмень", Phone = "+79990000000", Capital = 1500000m
                }
            });
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(testDirectory))
                Directory.Delete(testDirectory, true);
        }

        private Store CreateStore() => new Store
        {
            Id = 1,
            Name = "Магазин Центральный",
            Address = "Тюмень, улица Ленина, 10",
            Phone = "+79991112233",
            OwnerId = 1
        };

        private Product CreateProduct() => new Product
        {
            Id = 1,
            Name = "Молоко",
            Category = "Молочные продукты",
            Unit = "шт.",
            PurchasePrice = 60m,
            RetailPrice = 85m
        };

        private void PrepareStockReferences()
        {
            dataService.SaveStores(new List<Store> { CreateStore() });
            dataService.SaveProducts(new List<Product> { CreateProduct() });
        }

        private StockItem CreateStockItem(decimal quantity = 10m, decimal minimum = 2m) => new StockItem
        {
            StoreId = 1,
            ProductId = 1,
            Quantity = quantity,
            MinimumQuantity = minimum,
            UpdatedAt = DateTime.Now
        };

        private void PrepareDeliveryReferences()
        {
            dataService.SaveStores(new List<Store> { CreateStore() });
            dataService.SaveProducts(new List<Product> { CreateProduct() });
            dataService.SaveSuppliers(new List<Supplier>
            {
                new Supplier
                {
                    Id = 1, FullName = "Тестовый поставщик",
                    Address = "Тюмень", Phone = "+79990000001"
                }
            });
        }

        private Delivery CreateDelivery() => new Delivery
        {
            Id = 1,
            Date = DateTime.Now,
            SupplierId = 1,
            StoreId = 1,
            Status = "Ожидается"
        };

        private DeliveryItem CreateDeliveryItem() => new DeliveryItem
        {
            Id = 1,
            DeliveryId = 1,
            ProductId = 1,
            Quantity = 10m,
            PurchasePrice = 60m,
            ExpirationDate = DateTime.Now.AddMonths(1),
            RemainingQuantity = 0m
        };

        private void PrepareSaleReferences(decimal stockQuantity = 10m)
        {
            PrepareStockReferences();
            dataService.SaveStock(new List<StockItem> { CreateStockItem(stockQuantity) });
        }

        private Sale CreateSale() => new Sale
        {
            Id = 1,
            DateTime = DateTime.Now,
            StoreId = 1,
            TotalAmount = 0m
        };

        private SaleItem CreateSaleItem(decimal quantity = 2m) => new SaleItem
        {
            Id = 1,
            SaleId = 1,
            ProductId = 1,
            Quantity = quantity,
            UnitPrice = 0m,
            LineTotal = 0m,
            DeliveryItemId = 0
        };

        // ТЕСТЫ DATASERVICE

        [TestMethod]
        public void Constructor_CreatesAllCsvFiles()
        {
            Assert.AreEqual(9, Directory.GetFiles(testDirectory, "*.csv").Length);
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
            var product = CreateProduct();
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
            Assert.AreEqual(1, storeService.Search("Центральный").Count);
        }

        [TestMethod]
        public void Update_ValidStore_ChangesData()
        {
            storeService.Add(CreateStore());
            Store updatedStore = CreateStore();
            updatedStore.Name = "Магазин Северный";
            storeService.Update(updatedStore);
            Assert.AreEqual("Магазин Северный", storeService.GetById(1)!.Name);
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
            try { storeService.Add(store); }
            catch (InvalidOperationException) { exceptionThrown = true; }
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
                Capital = 500000m
            };
            OwnerService ownerService = new OwnerService(dataService);
            ownerService.Add(owner);
            Assert.AreEqual(2, dataService.ReadOwners().Count);
        }

        [TestMethod]
        public void Search_ExistingOwner_ReturnsOwner()
        {
            OwnerService ownerService = new OwnerService(dataService);
            Owner owner = new Owner
            {
                Id = 2,
                FullName = "Тестовый владелец",
                Address = "Тюмень",
                Phone = "89990000002",
                Capital = 300000m
            };
            ownerService.Add(owner);
            List<Owner> result = ownerService.Search("Тестовый владелец");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Тестовый владелец", result[0].FullName);
        }

        [TestMethod]
        public void Update_ValidOwner_ChangesData()
        {
            OwnerService ownerService = new OwnerService(dataService);
            Owner owner = dataService.ReadOwners()[0];
            owner.FullName = "Новое ФИО";
            ownerService.Update(owner);
            Assert.AreEqual("Новое ФИО", dataService.ReadOwners()[0].FullName);
        }

        [TestMethod]
        public void Delete_OwnerWithoutStores_RemovesOwner()
        {
            OwnerService ownerService = new OwnerService(dataService);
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
                    Id = 1, Name = "Тестовый магазин", Address = "Тюмень",
                    Phone = "89990000001", OwnerId = 1
                }
            });
            OwnerService ownerService = new OwnerService(dataService);
            bool exceptionThrown = false;
            try { ownerService.Delete(1); }
            catch (InvalidOperationException) { exceptionThrown = true; }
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
            SupplierService supplierService = new SupplierService(dataService);
            supplierService.Add(supplier);
            Assert.AreEqual(1, dataService.ReadSuppliers().Count);
        }

        [TestMethod]
        public void Search_ExistingSupplier_ReturnsSupplier()
        {
            SupplierService supplierService = new SupplierService(dataService);
            Supplier supplier = new Supplier
            {
                Id = 2,
                FullName = "Тестовый поставщик",
                Address = "Тюмень",
                Phone = "89990000002"
            };
            supplierService.Add(supplier);
            List<Supplier> result = supplierService.Search("Тестовый поставщик");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Тестовый поставщик", result[0].FullName);
        }

        [TestMethod]
        public void Update_ValidSupplier_ChangesData()
        {
            SupplierService supplierService = new SupplierService(dataService);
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
            Assert.AreEqual("Новое название",
                dataService.ReadSuppliers().First(x => x.Id == 2).FullName);
        }

        [TestMethod]
        public void Delete_SupplierWithoutDeliveries_RemovesSupplier()
        {
            SupplierService supplierService = new SupplierService(dataService);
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
                    Id = 1, FullName = "Тестовый поставщик",
                    Address = "Тюмень", Phone = "89990000001"
                }
            });
            dataService.SaveDeliveries(new List<Delivery>
            {
                new Delivery
                {
                    Id = 1, Date = DateTime.Now, SupplierId = 1,
                    StoreId = 1, Status = "Ожидается"
                }
            });
            SupplierService supplierService = new SupplierService(dataService);
            bool exceptionThrown = false;
            try { supplierService.Delete(1); }
            catch (InvalidOperationException) { exceptionThrown = true; }
            Assert.IsTrue(exceptionThrown);
        }

        // ТЕСТЫ PRODUCTSERVICE

        [TestMethod]
        public void Add_ValidProduct_ProductIsSaved()
        {
            productService.Add(CreateProduct());
            Assert.AreEqual(1, dataService.ReadProducts().Count);
        }

        [TestMethod]
        public void Search_ExistingName_ReturnsProduct()
        {
            dataService.SaveProducts(new List<Product> { CreateProduct() });
            var result = productService.Search("Молоко");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Молоко", result[0].Name);
        }

        [TestMethod]
        public void Update_ValidProduct_ChangesData()
        {
            dataService.SaveProducts(new List<Product> { CreateProduct() });
            Product updatedProduct = CreateProduct();
            updatedProduct.Name = "Кефир";
            updatedProduct.PurchasePrice = 65m;
            updatedProduct.RetailPrice = 90m;
            productService.Update(updatedProduct);
            var result = dataService.ReadProducts();
            Assert.AreEqual("Кефир", result[0].Name);
            Assert.AreEqual(90m, result[0].RetailPrice);
        }

        [TestMethod]
        public void Delete_ProductWithoutLinks_RemovesProduct()
        {
            dataService.SaveProducts(new List<Product> { CreateProduct() });
            productService.Delete(1);
            Assert.AreEqual(0, dataService.ReadProducts().Count);
        }

        [TestMethod]
        public void Delete_ProductWithStock_ThrowsException()
        {
            Product product = CreateProduct();
            productService.Add(product);
            dataService.SaveStock(new List<StockItem>
            {
                new StockItem
                {
                    StoreId = 1, ProductId = product.Id, Quantity = 10,
                    MinimumQuantity = 2, UpdatedAt = DateTime.Now
                }
            });
            try
            {
                productService.Delete(product.Id);
                Assert.Fail("Ожидалось исключение при удалении товара, связанного со складом.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual(
                    "Нельзя удалить товар, который связан со складом, поставками или продажами.",
                    ex.Message);
            }
        }

        // ТЕСТЫ STOCKSERVICE

        [TestMethod]
        public void AddOrUpdate_NewStockItem_SavesStock()
        {
            PrepareStockReferences();
            stockService.AddOrUpdate(CreateStockItem());
            var result = stockService.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(10m, result[0].Quantity);
            Assert.AreEqual(2m, result[0].MinimumQuantity);
        }

        [TestMethod]
        public void AddOrUpdate_ExistingStockItem_UpdatesQuantity()
        {
            PrepareStockReferences();
            dataService.SaveStock(new List<StockItem> { CreateStockItem(10m, 2m) });
            stockService.AddOrUpdate(CreateStockItem(15m, 4m));
            var result = stockService.GetByStoreAndProduct(1, 1);
            Assert.IsNotNull(result);
            Assert.AreEqual(15m, result!.Quantity);
            Assert.AreEqual(4m, result.MinimumQuantity);
        }

        [TestMethod]
        public void GetByStoreAndProduct_ExistingItem_ReturnsStock()
        {
            dataService.SaveStock(new List<StockItem> { CreateStockItem(7m, 2m) });
            var result = stockService.GetByStoreAndProduct(1, 1);
            Assert.IsNotNull(result);
            Assert.AreEqual(7m, result!.Quantity);
        }

        [TestMethod]
        public void GetByStore_ReturnsOnlySelectedStoreItems()
        {
            dataService.SaveStock(new List<StockItem>
            {
                CreateStockItem(10m, 2m),
                new StockItem
                {
                    StoreId = 2, ProductId = 1, Quantity = 5m,
                    MinimumQuantity = 1m, UpdatedAt = DateTime.Now
                }
            });
            var result = stockService.GetByStore(1);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(1, result[0].StoreId);
        }

        [TestMethod]
        public void GetLowStock_ReturnsItemsAtOrBelowMinimum()
        {
            dataService.SaveStock(new List<StockItem>
            {
                CreateStockItem(2m, 5m),
                new StockItem
                {
                    StoreId = 2, ProductId = 1, Quantity = 0m,
                    MinimumQuantity = 5m, UpdatedAt = DateTime.Now
                },
                new StockItem
                {
                    StoreId = 3, ProductId = 1, Quantity = 10m,
                    MinimumQuantity = 5m, UpdatedAt = DateTime.Now
                }
            });
            var result = stockService.GetLowStock();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(2m, result[0].Quantity);
        }

        [TestMethod]
        public void GetOutOfStock_ReturnsOnlyZeroQuantityItems()
        {
            dataService.SaveStock(new List<StockItem>
            {
                CreateStockItem(0m, 2m),
                new StockItem
                {
                    StoreId = 2, ProductId = 1, Quantity = 3m,
                    MinimumQuantity = 2m, UpdatedAt = DateTime.Now
                }
            });
            var result = stockService.GetOutOfStock();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(0m, result[0].Quantity);
        }

        [TestMethod]
        public void HasEnoughStock_ReturnsCorrectResult()
        {
            dataService.SaveStock(new List<StockItem> { CreateStockItem(10m, 2m) });
            Assert.IsTrue(stockService.HasEnoughStock(1, 1, 7));
            Assert.IsFalse(stockService.HasEnoughStock(1, 1, 11));
        }

        [TestMethod]
        public void AddOrUpdate_NegativeQuantity_ThrowsException()
        {
            PrepareStockReferences();
            try
            {
                stockService.AddOrUpdate(CreateStockItem(-1m, 2m));
                Assert.Fail("Ожидалось исключение при отрицательном количестве товара.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Количество товара не может быть отрицательным.", ex.Message);
            }
        }

        // ТЕСТЫ DELIVERYSERVICE

        [TestMethod]
        public void Add_ValidDelivery_SavesDeliveryAndItems()
        {
            PrepareDeliveryReferences();
            deliveryService.Add(CreateDelivery(), new List<DeliveryItem> { CreateDeliveryItem() });
            Assert.AreEqual(1, deliveryService.GetAll().Count);
            Assert.AreEqual("Ожидается", deliveryService.GetById(1)!.Status);
            Assert.AreEqual(1, deliveryService.GetItems(1).Count);
            Assert.AreEqual(0, dataService.ReadStock().Count);
        }

        [TestMethod]
        public void UpdateStatus_CompleteDelivery_IncreasesStock()
        {
            PrepareDeliveryReferences();
            deliveryService.Add(CreateDelivery(), new List<DeliveryItem> { CreateDeliveryItem() });
            deliveryService.UpdateStatus(1, "Выполнена");
            var stock = dataService.ReadStock();
            var item = deliveryService.GetItems(1)[0];
            Assert.AreEqual("Выполнена", deliveryService.GetById(1)!.Status);
            Assert.AreEqual(10m, stock[0].Quantity);
            Assert.AreEqual(10m, item.RemainingQuantity);
        }

        [TestMethod]
        public void UpdateStatus_CompleteDeliveryTwice_ThrowsException()
        {
            PrepareDeliveryReferences();
            deliveryService.Add(CreateDelivery(), new List<DeliveryItem> { CreateDeliveryItem() });
            deliveryService.UpdateStatus(1, "Выполнена");
            try
            {
                deliveryService.UpdateStatus(1, "Выполнена");
                Assert.Fail("Ожидался запрет повторного проведения поставки.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Выполненную поставку нельзя изменить повторно.", ex.Message);
            }
            Assert.AreEqual(10m, dataService.ReadStock()[0].Quantity);
        }

        [TestMethod]
        public void UpdateStatus_CancelDelivery_DoesNotChangeStock()
        {
            PrepareDeliveryReferences();
            deliveryService.Add(CreateDelivery(), new List<DeliveryItem> { CreateDeliveryItem() });
            deliveryService.UpdateStatus(1, "Отменена");
            Assert.AreEqual("Отменена", deliveryService.GetById(1)!.Status);
            Assert.AreEqual(0, dataService.ReadStock().Count);
        }

        [TestMethod]
        public void Add_UnknownSupplier_ThrowsException()
        {
            PrepareDeliveryReferences();
            Delivery delivery = CreateDelivery();
            delivery.SupplierId = 99;
            try
            {
                deliveryService.Add(delivery, new List<DeliveryItem> { CreateDeliveryItem() });
                Assert.Fail("Ожидалось исключение для отсутствующего поставщика.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Указанный поставщик не найден.", ex.Message);
            }
        }

        [TestMethod]
        public void AddDelivery_WithoutItems_ThrowsException()
        {
            PrepareDeliveryReferences();
            try
            {
                deliveryService.Add(CreateDelivery(), new List<DeliveryItem>());
                Assert.Fail("Ожидалось исключение для поставки без товаров.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Добавьте хотя бы один товар в поставку.", ex.Message);
            }
        }

        [TestMethod]
        public void Delete_PendingDelivery_RemovesDeliveryAndItems()
        {
            PrepareDeliveryReferences();
            deliveryService.Add(CreateDelivery(), new List<DeliveryItem> { CreateDeliveryItem() });
            deliveryService.Delete(1);
            Assert.AreEqual(0, deliveryService.GetAll().Count);
            Assert.AreEqual(0, dataService.ReadDeliveryItems().Count);
        }

        // ТЕСТЫ SALESERVICE

        [TestMethod]
        public void Add_ValidSale_SavesSaleAndItems()
        {
            PrepareSaleReferences();
            saleService.Add(CreateSale(), new List<SaleItem> { CreateSaleItem(2m) });
            Assert.AreEqual(1, saleService.GetAll().Count);
            Assert.AreEqual(1, saleService.GetItems(1).Count);
            Assert.AreEqual(170m, saleService.GetById(1)!.TotalAmount);
        }

        [TestMethod]
        public void Add_ValidSale_CalculatesTotalAmount()
        {
            PrepareSaleReferences();
            saleService.Add(CreateSale(), new List<SaleItem> { CreateSaleItem(3m) });
            Assert.AreEqual(255m, dataService.ReadSales()[0].TotalAmount);
            Assert.AreEqual(85m, dataService.ReadSaleItems()[0].UnitPrice);
            Assert.AreEqual(255m, dataService.ReadSaleItems()[0].LineTotal);
        }

        [TestMethod]
        public void Add_ValidSale_DecreasesStock()
        {
            PrepareSaleReferences(10m);
            saleService.Add(CreateSale(), new List<SaleItem> { CreateSaleItem(4m) });
            Assert.AreEqual(6m, dataService.ReadStock()[0].Quantity);
        }

        [TestMethod]
        public void Add_InsufficientStock_ThrowsException()
        {
            PrepareSaleReferences(3m);
            try
            {
                saleService.Add(CreateSale(), new List<SaleItem> { CreateSaleItem(4m) });
                Assert.Fail("Ожидалась ошибка при недостаточном количестве товара.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Недостаточно товара с номером 1 на складе.", ex.Message);
            }
            Assert.AreEqual(3m, dataService.ReadStock()[0].Quantity);
            Assert.AreEqual(0, dataService.ReadSales().Count);
        }

        [TestMethod]
        public void AddSale_WithoutItems_ThrowsException()
        {
            PrepareSaleReferences();
            try
            {
                saleService.Add(CreateSale(), new List<SaleItem>());
                Assert.Fail("Ожидалась ошибка при создании продажи без товаров.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Добавьте хотя бы один товар в продажу.", ex.Message);
            }
        }

        [TestMethod]
        public void Add_UnknownStore_ThrowsException()
        {
            PrepareSaleReferences();
            Sale sale = CreateSale();
            sale.StoreId = 99;
            try
            {
                saleService.Add(sale, new List<SaleItem> { CreateSaleItem() });
                Assert.Fail("Ожидалась ошибка для отсутствующего магазина.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Указанный магазин не найден.", ex.Message);
            }
        }

        [TestMethod]
        public void GetById_ExistingSale_ReturnsSale()
        {
            PrepareSaleReferences();
            saleService.Add(CreateSale(), new List<SaleItem> { CreateSaleItem() });
            var result = saleService.GetById(1);
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result!.Id);
            Assert.AreEqual(170m, result.TotalAmount);
        }

        // ТЕСТЫ NOTIFICATIONSERVICE

        [TestMethod]
        public void GetLowStockNotifications_ReturnsItemsBelowMinimum()
        {
            dataService.SaveStock(new List<StockItem>
            {
                CreateStockItem(2m, 5m),
                new StockItem
                {
                    StoreId = 2, ProductId = 1, Quantity = 0m,
                    MinimumQuantity = 5m, UpdatedAt = DateTime.Now
                },
                new StockItem
                {
                    StoreId = 3, ProductId = 1, Quantity = 10m,
                    MinimumQuantity = 5m, UpdatedAt = DateTime.Now
                }
            });

            var result = notificationService.GetLowStockNotifications();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(2m, result[0].Quantity);
        }

        [TestMethod]
        public void GetOutOfStockNotifications_ReturnsOnlyZeroQuantityItems()
        {
            dataService.SaveStock(new List<StockItem>
            {
                CreateStockItem(0m, 5m),
                new StockItem
                {
                    StoreId = 2, ProductId = 1, Quantity = 3m,
                    MinimumQuantity = 5m, UpdatedAt = DateTime.Now
                }
            });

            var result = notificationService.GetOutOfStockNotifications();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(0m, result[0].Quantity);
        }

        [TestMethod]
        public void GetExpiringItems_ReturnsItemsExpiringWithinThreeDays()
        {
            PrepareDeliveryReferences();

            dataService.SaveDeliveries(new List<Delivery>
            {
                new Delivery
                {
                    Id = 1, Date = DateTime.Now, SupplierId = 1,
                    StoreId = 1, Status = "Выполнена"
                }
            });

            dataService.SaveDeliveryItems(new List<DeliveryItem>
            {
                new DeliveryItem
                {
                    Id = 1, DeliveryId = 1, ProductId = 1, Quantity = 10m,
                    PurchasePrice = 60m, ExpirationDate = DateTime.Today.AddDays(2),
                    RemainingQuantity = 5m
                },
                new DeliveryItem
                {
                    Id = 2, DeliveryId = 1, ProductId = 1, Quantity = 10m,
                    PurchasePrice = 60m, ExpirationDate = DateTime.Today.AddDays(10),
                    RemainingQuantity = 5m
                }
            });

            var result = notificationService.GetExpiringItems();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(1, result[0].Id);
        }

        [TestMethod]
        public void GetNotificationsCount_ReturnsTotalNotifications()
        {
            dataService.SaveStock(new List<StockItem>
            {
                CreateStockItem(2m, 5m),
                new StockItem
                {
                    StoreId = 2, ProductId = 1, Quantity = 0m,
                    MinimumQuantity = 5m, UpdatedAt = DateTime.Now
                }
            });

            PrepareDeliveryReferences();

            dataService.SaveDeliveries(new List<Delivery>
            {
                new Delivery
                {
                    Id = 1, Date = DateTime.Now, SupplierId = 1,
                    StoreId = 1, Status = "Выполнена"
                }
            });

            dataService.SaveDeliveryItems(new List<DeliveryItem>
            {
                new DeliveryItem
                {
                    Id = 1, DeliveryId = 1, ProductId = 1, Quantity = 10m,
                    PurchasePrice = 60m, ExpirationDate = DateTime.Today.AddDays(1),
                    RemainingQuantity = 5m
                }
            });

            Assert.AreEqual(3, notificationService.GetNotificationsCount());
        }

        // ТЕСТЫ STATISTICSSERVICE

        [TestMethod]
        public void OwnersStatistics_CalculatesSumAvgMinMaxCorrectly()
        {
            dataService.SaveOwners(new List<Owner>
            {
                new Owner { Id = 1, FullName = "Владелец 1", Address = "Тюмень", Phone = "111", Capital = 1000000m },
                new Owner { Id = 2, FullName = "Владелец 2", Address = "Тюмень", Phone = "222", Capital = 3000000m }
            });

            Assert.AreEqual(2, statisticsService.GetOwnersCount());
            Assert.AreEqual(4000000m, statisticsService.GetTotalOwnersCapital());
            Assert.AreEqual(2000000m, statisticsService.GetAverageOwnersCapital());
            Assert.AreEqual(1000000m, statisticsService.GetMinOwnersCapital());
            Assert.AreEqual(3000000m, statisticsService.GetMaxOwnersCapital());
        }

        [TestMethod]
        public void DeliveriesStatistics_CalculatesCostsAndChartDataCorrectly()
        {
            PrepareDeliveryReferences();

            deliveryService.Add(
                new Delivery { Id = 1, Date = DateTime.Now, SupplierId = 1, StoreId = 1 },
                new List<DeliveryItem>
                {
                    new DeliveryItem { Id = 1, DeliveryId = 1, ProductId = 1, Quantity = 10m, PurchasePrice = 50m }
                });

            deliveryService.Add(
                new Delivery { Id = 2, Date = DateTime.Now, SupplierId = 1, StoreId = 1 },
                new List<DeliveryItem>
                {
                    new DeliveryItem { Id = 2, DeliveryId = 2, ProductId = 1, Quantity = 20m, PurchasePrice = 75m }
                });

            Assert.AreEqual(2, statisticsService.GetDeliveriesCount());
            Assert.AreEqual(2000m, statisticsService.GetTotalDeliveriesCost());
            Assert.AreEqual(1000m, statisticsService.GetAverageDeliveryCost());
            Assert.AreEqual(500m, statisticsService.GetMinDeliveryCost());
            Assert.AreEqual(1500m, statisticsService.GetMaxDeliveryCost());

            var chartData = statisticsService.GetDeliveriesCostByStore();
            Assert.AreEqual(1, chartData.Count);
            Assert.AreEqual(2000m, chartData["Магазин Центральный"]);
        }

        [TestMethod]
        public void SalesStatistics_CalculatesRevenueCorrectly()
        {
            PrepareSaleReferences(20m);

            saleService.Add(
                new Sale { Id = 1, DateTime = DateTime.Now, StoreId = 1 },
                new List<SaleItem> { new SaleItem { Id = 1, SaleId = 1, ProductId = 1, Quantity = 2m } });

            saleService.Add(
                new Sale { Id = 2, DateTime = DateTime.Now, StoreId = 1 },
                new List<SaleItem> { new SaleItem { Id = 2, SaleId = 2, ProductId = 1, Quantity = 4m } });

            Assert.AreEqual(2, statisticsService.GetSalesCount());
            Assert.AreEqual(510m, statisticsService.GetTotalSalesRevenue());
            Assert.AreEqual(255m, statisticsService.GetAverageSaleAmount());

            var chartData = statisticsService.GetSalesRevenueByStore();
            Assert.AreEqual(510m, chartData["Магазин Центральный"]);
        }
    }
}

