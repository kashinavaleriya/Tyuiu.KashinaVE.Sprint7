
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib
{

    /// Сервис для создания, чтения и сохранения CSV-файлов.

    public class DataService
    {
        private readonly string dataDirectory;

        private static readonly Encoding CsvEncoding =
            new UTF8Encoding(true);

        private const char Separator = ';';

        public DataService(string? directory = null)
        {
            dataDirectory = directory ??

                Path.Combine(AppContext.BaseDirectory, "Данные");

            Directory.CreateDirectory(dataDirectory);

            CreateFile("Владельцы.csv",
                "Номер;ФИО;Адрес;Телефон;Капитал");

            CreateFile("Магазины.csv",
                "Номер;Название;Адрес;Телефон;НомерВладельца");

            CreateFile("Поставщики.csv",
                "Номер;ФИО;Адрес;Телефон");

            CreateFile("Товары.csv",
                "Номер;Название;Категория;ЕдиницаИзмерения;ЗакупочнаяЦена;РозничнаяЦена");

            CreateFile("Остатки.csv",
                "НомерМагазина;НомерТовара;Количество;МинимальноеКоличество;ДатаОбновления");

            CreateFile("Поставки.csv",
                "Номер;Дата;НомерПоставщика;НомерМагазина;Статус");

            CreateFile("СоставПоставок.csv",
                "НомерПозиции;НомерПоставки;НомерТовара;Количество;ЗакупочнаяЦена;СрокГодности;ОстатокПартии");

            CreateFile("Продажи.csv",
                "Номер;ДатаВремя;НомерМагазина;ОбщаяСумма");

            CreateFile("СоставПродаж.csv",
                "НомерПозиции;НомерПродажи;НомерТовара;Количество;ЦенаЗаЕдиницу;СуммаПозиции;НомерПозицииПоставки");
        }

        public string DataDirectory => dataDirectory;

        private string GetFilePath(string fileName)
        {
            return Path.Combine(dataDirectory, fileName);
        }

        private void CreateFile(string fileName, string header)
        {
            string path = GetFilePath(fileName);

            if (!File.Exists(path))
            {
                File.WriteAllText(
                    path,
                    header + Environment.NewLine,
                    CsvEncoding);
            }
        }

        private List<T> Read<T>(
            string fileName,
            Func<string[], T> converter)
        {
            string path = GetFilePath(fileName);

            if (!File.Exists(path))
                return new List<T>();

            string[] lines = File.ReadAllLines(path, CsvEncoding);

            return lines
                .Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => converter(ParseLine(line)))
                .ToList();
        }

        private void Save<T>(
            string fileName,
            string header,
            IEnumerable<T> items,
            Func<T, string[]> converter)
        {
            List<string> lines = new List<string>
            {
                header
            };

            foreach (T item in items)
            {
                string[] fields = converter(item);

                lines.Add(string.Join(
                    Separator,
                    fields.Select(EscapeField)));
            }

            File.WriteAllLines(
                GetFilePath(fileName),
                lines,
                CsvEncoding);
        }

        private static string EscapeField(string value)
        {
            if (value.Contains(Separator) ||
                value.Contains('"') ||
                value.Contains('\n') ||
                value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }

        private static string[] ParseLine(string line)
        {
            List<string> fields = new List<string>();
            StringBuilder field = new StringBuilder();

            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char current = line[i];

                if (current == '"')
                {
                    if (inQuotes &&
                        i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (current == Separator && !inQuotes)
                {
                    fields.Add(field.ToString());
                    field.Clear();
                }
                else
                {
                    field.Append(current);
                }
            }

            fields.Add(field.ToString());

            return fields.ToArray();
        }

        private static int Int(string value)
        {
            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        private static decimal Dec(string value)
        {
            return decimal.Parse(
                value,
                CultureInfo.InvariantCulture);
        }

        private static string Number(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static string Number(decimal value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static DateTime Date(string value)
        {
            return DateTime.ParseExact(
                value,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);
        }

        private static string DateString(DateTime value)
        {
            return value.ToString(
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);
        }

        private static DateTime? NullableDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return DateTime.ParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);
        }

        private static string NullableDateString(DateTime? value)
        {
            return value.HasValue
                ? value.Value.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture)
                : string.Empty;
        }

        // Владельцы

        public List<Owner> ReadOwners()
        {
            return Read("Владельцы.csv", f => new Owner
            {
                Id = Int(f[0]),
                FullName = f[1],
                Address = f[2],
                Phone = f[3],
                Capital = Dec(f[4])
            });
        }

        public void SaveOwners(IEnumerable<Owner> items)
        {
            Save("Владельцы.csv",
                "Номер;ФИО;Адрес;Телефон;Капитал",
                items,
                x => new[]
                {
                    Number(x.Id), x.FullName, x.Address,
                    x.Phone, Number(x.Capital)
                });
        }

        // Магазины

        public List<Store> ReadStores()
        {
            return Read("Магазины.csv", f => new Store
            {
                Id = Int(f[0]),
                Name = f[1],
                Address = f[2],
                Phone = f[3],
                OwnerId = Int(f[4])
            });
        }

        public void SaveStores(IEnumerable<Store> items)
        {
            Save("Магазины.csv",
                "Номер;Название;Адрес;Телефон;НомерВладельца",
                items,
                x => new[]
                {
                    Number(x.Id), x.Name, x.Address,
                    x.Phone, Number(x.OwnerId)
                });
        }

        // Поставщики

        public List<Supplier> ReadSuppliers()
        {
            return Read("Поставщики.csv", f => new Supplier
            {
                Id = Int(f[0]),
                FullName = f[1],
                Address = f[2],
                Phone = f[3]
            });
        }

        public void SaveSuppliers(IEnumerable<Supplier> items)
        {
            Save("Поставщики.csv",
                "Номер;ФИО;Адрес;Телефон",
                items,
                x => new[]
                {
                    Number(x.Id), x.FullName,
                    x.Address, x.Phone
                });
        }

        // Товары

        public List<Product> ReadProducts()
        {
            return Read("Товары.csv", f => new Product
            {
                Id = Int(f[0]),
                Name = f[1],
                Category = f[2],
                Unit = f[3],
                PurchasePrice = Dec(f[4]),
                RetailPrice = Dec(f[5])
            });
        }

        public void SaveProducts(IEnumerable<Product> items)
        {
            Save("Товары.csv",
                "Номер;Название;Категория;ЕдиницаИзмерения;ЗакупочнаяЦена;РозничнаяЦена",
                items,
                x => new[]
                {
                    Number(x.Id), x.Name, x.Category,
                    x.Unit, Number(x.PurchasePrice),
                    Number(x.RetailPrice)
                });
        }

        // Складские остатки

        public List<StockItem> ReadStock()
        {
            return Read("Остатки.csv", f => new StockItem
            {
                StoreId = Int(f[0]),
                ProductId = Int(f[1]),
                Quantity = Dec(f[2]),
                MinimumQuantity = Dec(f[3]),
                UpdatedAt = Date(f[4])
            });
        }

        public void SaveStock(IEnumerable<StockItem> items)
        {
            Save("Остатки.csv",
                "НомерМагазина;НомерТовара;Количество;МинимальноеКоличество;ДатаОбновления",
                items,
                x => new[]
                {
                    Number(x.StoreId), Number(x.ProductId),
                    Number(x.Quantity), Number(x.MinimumQuantity),
                    DateString(x.UpdatedAt)
                });
        }

        // Поставки

        public List<Delivery> ReadDeliveries()
        {
            return Read("Поставки.csv", f => new Delivery
            {
                Id = Int(f[0]),
                Date = Date(f[1]),
                SupplierId = Int(f[2]),
                StoreId = Int(f[3]),
                Status = f[4]
            });
        }

        public void SaveDeliveries(IEnumerable<Delivery> items)
        {
            Save("Поставки.csv",
                "Номер;Дата;НомерПоставщика;НомерМагазина;Статус",
                items,
                x => new[]
                {
                    Number(x.Id), DateString(x.Date),
                    Number(x.SupplierId), Number(x.StoreId),
                    x.Status
                });
        }

        // Состав поставок

        public List<DeliveryItem> ReadDeliveryItems()
        {
            return Read("СоставПоставок.csv", f => new DeliveryItem
            {
                Id = Int(f[0]),
                DeliveryId = Int(f[1]),
                ProductId = Int(f[2]),
                Quantity = Dec(f[3]),
                PurchasePrice = Dec(f[4]),
                ExpirationDate = NullableDate(f[5]),
                RemainingQuantity = Dec(f[6])
            });
        }

        public void SaveDeliveryItems(IEnumerable<DeliveryItem> items)
        {
            Save("СоставПоставок.csv",
                "НомерПозиции;НомерПоставки;НомерТовара;Количество;ЗакупочнаяЦена;СрокГодности;ОстатокПартии",
                items,
                x => new[]
                {
                    Number(x.Id), Number(x.DeliveryId),
                    Number(x.ProductId), Number(x.Quantity),
                    Number(x.PurchasePrice),
                    NullableDateString(x.ExpirationDate),
                    Number(x.RemainingQuantity)
                });
        }

        // Продажи

        public List<Sale> ReadSales()
        {
            return Read("Продажи.csv", f => new Sale
            {
                Id = Int(f[0]),
                DateTime = Date(f[1]),
                StoreId = Int(f[2]),
                TotalAmount = Dec(f[3])
            });
        }

        public void SaveSales(IEnumerable<Sale> items)
        {
            Save("Продажи.csv",
                "Номер;ДатаВремя;НомерМагазина;ОбщаяСумма",
                items,
                x => new[]
                {
                    Number(x.Id), DateString(x.DateTime),
                    Number(x.StoreId), Number(x.TotalAmount)
                });
        }

        // Состав продаж

        public List<SaleItem> ReadSaleItems()
        {
            return Read("СоставПродаж.csv", f => new SaleItem
            {
                Id = Int(f[0]),
                SaleId = Int(f[1]),
                ProductId = Int(f[2]),
                Quantity = Dec(f[3]),
                UnitPrice = Dec(f[4]),
                LineTotal = Dec(f[5]),
                DeliveryItemId = Int(f[6])
            });
        }

        public void SaveSaleItems(IEnumerable<SaleItem> items)
        {
            Save("СоставПродаж.csv",
                "НомерПозиции;НомерПродажи;НомерТовара;Количество;ЦенаЗаЕдиницу;СуммаПозиции;НомерПозицииПоставки",
                items,
                x => new[]
                {
                    Number(x.Id), Number(x.SaleId),
                    Number(x.ProductId), Number(x.Quantity),
                    Number(x.UnitPrice), Number(x.LineTotal),
                    Number(x.DeliveryItemId)
                });
        }
    }
}

