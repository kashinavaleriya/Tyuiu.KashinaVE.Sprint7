using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Button = System.Windows.Forms.Button;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService;
        private readonly OwnerService ownerService;
        private readonly StoreService storeService;
        private readonly SupplierService supplierService;
        private readonly ProductService productService;
        private readonly StockService stockService;
        private readonly DeliveryService deliveryService;
        private readonly SaleService saleService;
        private readonly NotificationService notificationService;
        private readonly StatisticsService statisticsService;

        private string currentSection = "Dashboard";
        private bool suppressFilterEvents = false;

        public FormMain()
        {
            InitializeComponent();

            dataService = new DataService();
            ownerService = new OwnerService(dataService);
            storeService = new StoreService(dataService);
            supplierService = new SupplierService(dataService);
            productService = new ProductService(dataService);
            stockService = new StockService(dataService);
            deliveryService = new DeliveryService(dataService);
            saleService = new SaleService(dataService);
            notificationService = new NotificationService(dataService);
            statisticsService = new StatisticsService(dataService);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            SelectSection("Dashboard", buttonNavDashboard_KVE);
        }

        private void NavigationButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            string section = btn.Name switch
            {
                "buttonNavDashboard_KVE" => "Dashboard",
                "buttonNavStores_KVE" => "Stores",
                "buttonNavOwners_KVE" => "Owners",
                "buttonNavSuppliers_KVE" => "Suppliers",
                "buttonNavProducts_KVE" => "Products",
                "buttonNavStock_KVE" => "Stock",
                "buttonNavDeliveries_KVE" => "Deliveries",
                "buttonNavSales_KVE" => "Sales",
                "buttonNavStats_KVE" => "Stats",
                _ => "Dashboard"
            };

            SelectSection(section, btn);
        }

        private void SelectSection(string section, Button activeButton)
        {
            currentSection = section;

            foreach (Control ctrl in panelSidebar_KVE.Controls)
            {
                if (ctrl is Button b && b != buttonNavAbout_KVE)
                {
                    b.BackColor = Color.Transparent;
                    b.ForeColor = Color.FromArgb(40, 44, 52);
                    b.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                }
            }

            activeButton.BackColor = Color.FromArgb(224, 238, 252);
            activeButton.ForeColor = Color.FromArgb(0, 103, 192);
            activeButton.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);

            bool isTableSection = section != "Dashboard" && section != "Stats";

            toolStripActions_KVE.Visible = isTableSection;
            panelFilterBar_KVE.Visible = isTableSection;
            dataGridViewMain_KVE.Visible = isTableSection;
            panelDashboard_KVE.Visible = section == "Dashboard";
            panelStatsView_KVE.Visible = section == "Stats";

            toolStripButtonAdd_KVE.Visible = true;
            toolStripButtonEdit_KVE.Visible = section != "Deliveries" && section != "Sales";
            toolStripButtonDelete_KVE.Visible = section != "Stock" && section != "Sales";
            toolStripButtonComplete_KVE.Visible = section == "Deliveries";
            toolStripButtonCancel_KVE.Visible = section == "Deliveries";

            labelSectionTitle_KVE.Text = activeButton.Text;

            if (isTableSection)
            {
                SetupFiltersAndSortForSection(section);
                ApplyFilterAndSort();
            }
            else if (section == "Dashboard")
            {
                BuildDashboardView();
            }
            else if (section == "Stats")
            {
                BuildStatisticsView();
            }
        }

        private void RefreshCurrentSection()
        {
            if (currentSection == "Dashboard") BuildDashboardView();
            else if (currentSection == "Stats") BuildStatisticsView();
            else ApplyFilterAndSort();
        }

        private void SetupFiltersAndSortForSection(string section)
        {
            suppressFilterEvents = true;
            textBoxSearch_KVE.Clear();
            comboBoxFilter_KVE.Items.Clear();
            comboBoxSort_KVE.Items.Clear();

            switch (section)
            {
                case "Stores":
                    comboBoxFilter_KVE.Items.Add("Все владельцы");
                    foreach (var o in ownerService.GetAll())
                        comboBoxFilter_KVE.Items.Add($"{o.Id}: {o.FullName}");
                    comboBoxSort_KVE.Items.AddRange(new object[] { "По номеру", "По названию (А-Я)", "По названию (Я-А)" });
                    break;

                case "Owners":
                    comboBoxFilter_KVE.Items.AddRange(new object[] { "Все владельцы", "Капитал > 1 000 000 ₽", "Капитал <= 1 000 000 ₽" });
                    comboBoxSort_KVE.Items.AddRange(new object[] { "По номеру", "По ФИО (А-Я)", "Капитал (по возрастанию)", "Капитал (по убыванию)" });
                    break;

                case "Suppliers":
                    comboBoxFilter_KVE.Items.Add("Все поставщики");
                    comboBoxSort_KVE.Items.AddRange(new object[] { "По номеру", "По названию/ФИО (А-Я)", "По названию/ФИО (Я-А)" });
                    break;

                case "Products":
                    comboBoxFilter_KVE.Items.Add("Все категории");
                    foreach (var cat in productService.GetAll().Select(p => p.Category).Distinct())
                        comboBoxFilter_KVE.Items.Add(cat);
                    comboBoxSort_KVE.Items.AddRange(new object[] { "По номеру", "По названию (А-Я)", "Розничная цена (возр.)", "Розничная цена (убыв.)" });
                    break;

                case "Stock":
                    comboBoxFilter_KVE.Items.AddRange(new object[] { "Все остатки", "Ниже минимума", "Нет в наличии (0)" });
                    foreach (var s in storeService.GetAll())
                        comboBoxFilter_KVE.Items.Add($"Магазин #{s.Id}: {s.Name}");
                    comboBoxSort_KVE.Items.AddRange(new object[] { "По магазину", "Остаток (по возрастанию)", "Остаток (по убыванию)" });
                    break;

                case "Deliveries":
                    comboBoxFilter_KVE.Items.AddRange(new object[] { "Все поставки", "Ожидается", "Выполнена", "Отменена" });
                    comboBoxSort_KVE.Items.AddRange(new object[] { "По номеру", "По дате (сначала новые)", "Стоимость (по убыванию)" });
                    break;

                case "Sales":
                    comboBoxFilter_KVE.Items.Add("Все продажи");
                    foreach (var s in storeService.GetAll())
                        comboBoxFilter_KVE.Items.Add($"Магазин #{s.Id}: {s.Name}");
                    comboBoxSort_KVE.Items.AddRange(new object[] { "По номеру", "По дате (сначала новые)", "Сумма чека (по убыванию)" });
                    break;
            }

            if (comboBoxFilter_KVE.Items.Count > 0) comboBoxFilter_KVE.SelectedIndex = 0;
            if (comboBoxSort_KVE.Items.Count > 0) comboBoxSort_KVE.SelectedIndex = 0;
            suppressFilterEvents = false;
        }

        private void ApplyFilterAndSort()
        {
            if (suppressFilterEvents) return;

            string query = textBoxSearch_KVE.Text.Trim();
            string filter = comboBoxFilter_KVE.SelectedItem?.ToString() ?? "";
            string sort = comboBoxSort_KVE.SelectedItem?.ToString() ?? "";

            dataGridViewMain_KVE.DataSource = null;
            dataGridViewMain_KVE.Columns.Clear();

            switch (currentSection)
            {
                case "Stores":
                    var owners = ownerService.GetAll().ToDictionary(o => o.Id, o => o.FullName);
                    var stores = storeService.Search(query);
                    if (filter.Contains(':'))
                    {
                        int ownerId = int.Parse(filter.Split(':')[0]);
                        stores = stores.Where(s => s.OwnerId == ownerId).ToList();
                    }
                    stores = sort switch
                    {
                        "По названию (А-Я)" => stores.OrderBy(s => s.Name).ToList(),
                        "По названию (Я-А)" => stores.OrderByDescending(s => s.Name).ToList(),
                        _ => stores.OrderBy(s => s.Id).ToList()
                    };
                    dataGridViewMain_KVE.DataSource = stores.Select(s => new
                    {
                        Номер = s.Id,
                        Название = s.Name,
                        Адрес = s.Address,
                        Телефон = s.Phone,
                        Владелец = owners.TryGetValue(s.OwnerId, out var fn) ? $"{s.OwnerId} — {fn}" : s.OwnerId.ToString()
                    }).ToList();
                    toolStripStatusLabelInfo_KVE.Text = $"Отображено магазинов: {stores.Count}";
                    break;

                case "Owners":
                    var ownerList = ownerService.Search(query);
                    if (filter == "Капитал > 1 000 000 ₽") ownerList = ownerList.Where(o => o.Capital > 1000000m).ToList();
                    else if (filter == "Капитал <= 1 000 000 ₽") ownerList = ownerList.Where(o => o.Capital <= 1000000m).ToList();

                    ownerList = sort switch
                    {
                        "По ФИО (А-Я)" => ownerList.OrderBy(o => o.FullName).ToList(),
                        "Капитал (по возрастанию)" => ownerList.OrderBy(o => o.Capital).ToList(),
                        "Капитал (по убыванию)" => ownerList.OrderByDescending(o => o.Capital).ToList(),
                        _ => ownerList.OrderBy(o => o.Id).ToList()
                    };
                    dataGridViewMain_KVE.DataSource = ownerList.Select(o => new
                    {
                        Номер = o.Id,
                        ФИО = o.FullName,
                        Адрес = o.Address,
                        Телефон = o.Phone,
                        Капитал = o.Capital.ToString("N2") + " ₽"
                    }).ToList();
                    toolStripStatusLabelInfo_KVE.Text = $"Владельцев: {ownerList.Count} | Общий капитал: {ownerList.Sum(o => o.Capital):N2} ₽";
                    break;

                case "Suppliers":
                    var suppliers = supplierService.Search(query);
                    suppliers = sort switch
                    {
                        "По названию/ФИО (А-Я)" => suppliers.OrderBy(s => s.FullName).ToList(),
                        "По названию/ФИО (Я-А)" => suppliers.OrderByDescending(s => s.FullName).ToList(),
                        _ => suppliers.OrderBy(s => s.Id).ToList()
                    };
                    dataGridViewMain_KVE.DataSource = suppliers.Select(s => new
                    {
                        Номер = s.Id,
                        ФИО_или_Название = s.FullName,
                        Адрес = s.Address,
                        Телефон = s.Phone
                    }).ToList();
                    toolStripStatusLabelInfo_KVE.Text = $"Отображено поставщиков: {suppliers.Count}";
                    break;

                case "Products":
                    var products = productService.Search(query);
                    if (!string.IsNullOrEmpty(filter) && filter != "Все категории")
                        products = products.Where(p => p.Category == filter).ToList();

                    products = sort switch
                    {
                        "По названию (А-Я)" => products.OrderBy(p => p.Name).ToList(),
                        "Розничная цена (возр.)" => products.OrderBy(p => p.RetailPrice).ToList(),
                        "Розничная цена (убыв.)" => products.OrderByDescending(p => p.RetailPrice).ToList(),
                        _ => products.OrderBy(p => p.Id).ToList()
                    };
                    dataGridViewMain_KVE.DataSource = products.Select(p => new
                    {
                        Номер = p.Id,
                        Название = p.Name,
                        Категория = p.Category,
                        Ед_изм = p.Unit,
                        Закупочная_цена = p.PurchasePrice.ToString("N2") + " ₽",
                        Розничная_цена = p.RetailPrice.ToString("N2") + " ₽"
                    }).ToList();
                    toolStripStatusLabelInfo_KVE.Text = $"Товаров в каталоге: {products.Count}";
                    break;

                case "Stock":
                    var storeMap = storeService.GetAll().ToDictionary(s => s.Id, s => s.Name);
                    var prodMap = productService.GetAll().ToDictionary(p => p.Id, p => p);
                    var stock = stockService.GetAll();

                    if (filter == "Ниже минимума")
                        stock = stock.Where(s => s.Quantity > 0 && s.Quantity <= s.MinimumQuantity).ToList();
                    else if (filter == "Нет в наличии (0)")
                        stock = stock.Where(s => s.Quantity == 0).ToList();
                    else if (filter.StartsWith("Магазин #"))
                    {
                        int stId = int.Parse(filter.Split('#')[1].Split(':')[0]);
                        stock = stock.Where(s => s.StoreId == stId).ToList();
                    }

                    if (!string.IsNullOrEmpty(query))
                    {
                        stock = stock.Where(s =>
                            (storeMap.TryGetValue(s.StoreId, out var sn) && sn.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                            (prodMap.TryGetValue(s.ProductId, out var pr) && pr.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                        ).ToList();
                    }

                    stock = sort switch
                    {
                        "Остаток (по возрастанию)" => stock.OrderBy(s => s.Quantity).ToList(),
                        "Остаток (по убыванию)" => stock.OrderByDescending(s => s.Quantity).ToList(),
                        _ => stock.OrderBy(s => s.StoreId).ThenBy(s => s.ProductId).ToList()
                    };

                    dataGridViewMain_KVE.DataSource = stock.Select(s => new
                    {
                        КодМагазина = s.StoreId,
                        Магазин = storeMap.TryGetValue(s.StoreId, out var sn) ? sn : s.StoreId.ToString(),
                        КодТовара = s.ProductId,
                        Товар = prodMap.TryGetValue(s.ProductId, out var pr) ? pr.Name : s.ProductId.ToString(),
                        Остаток = s.Quantity,
                        Минимум = s.MinimumQuantity,
                        Обновлено = s.UpdatedAt.ToString("dd.MM.yyyy HH:mm")
                    }).ToList();
                    toolStripStatusLabelInfo_KVE.Text = $"Позиций на складе: {stock.Count}";
                    break;

                case "Deliveries":
                    var supMap = supplierService.GetAll().ToDictionary(s => s.Id, s => s.FullName);
                    var stMap = storeService.GetAll().ToDictionary(s => s.Id, s => s.Name);
                    var allDelivItems = dataService.ReadDeliveryItems();
                    var deliveries = deliveryService.GetAll();

                    if (filter == "Ожидается" || filter == "Выполнена" || filter == "Отменена")
                        deliveries = deliveries.Where(d => d.Status == filter).ToList();

                    if (!string.IsNullOrEmpty(query))
                    {
                        deliveries = deliveries.Where(d =>
                            d.Id.ToString().Contains(query) ||
                            (supMap.TryGetValue(d.SupplierId, out var spn) && spn.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                            (stMap.TryGetValue(d.StoreId, out var stn) && stn.Contains(query, StringComparison.OrdinalIgnoreCase))
                        ).ToList();
                    }

                    var delivView = deliveries.Select(d => new
                    {
                        Delivery = d,
                        Cost = allDelivItems.Where(i => i.DeliveryId == d.Id).Sum(i => i.Quantity * i.PurchasePrice)
                    }).ToList();

                    delivView = sort switch
                    {
                        "По дате (сначала новые)" => delivView.OrderByDescending(x => x.Delivery.Date).ToList(),
                        "Стоимость (по убыванию)" => delivView.OrderByDescending(x => x.Cost).ToList(),
                        _ => delivView.OrderBy(x => x.Delivery.Id).ToList()
                    };

                    dataGridViewMain_KVE.DataSource = delivView.Select(x => new
                    {
                        Номер = x.Delivery.Id,
                        Дата = x.Delivery.Date.ToString("dd.MM.yyyy"),
                        Поставщик = supMap.TryGetValue(x.Delivery.SupplierId, out var spn) ? spn : x.Delivery.SupplierId.ToString(),
                        Магазин = stMap.TryGetValue(x.Delivery.StoreId, out var stn) ? stn : x.Delivery.StoreId.ToString(),
                        Стоимость = x.Cost.ToString("N2") + " ₽",
                        Статус = x.Delivery.Status
                    }).ToList();
                    toolStripStatusLabelInfo_KVE.Text = $"Поставок: {delivView.Count} | Общая стоимость: {delivView.Sum(x => x.Cost):N2} ₽";
                    break;

                case "Sales":
                    var sMap = storeService.GetAll().ToDictionary(s => s.Id, s => s.Name);
                    var sales = saleService.GetAll();

                    if (filter.StartsWith("Магазин #"))
                    {
                        int stId = int.Parse(filter.Split('#')[1].Split(':')[0]);
                        sales = sales.Where(s => s.StoreId == stId).ToList();
                    }

                    if (!string.IsNullOrEmpty(query))
                    {
                        sales = sales.Where(s =>
                            s.Id.ToString().Contains(query) ||
                            (sMap.TryGetValue(s.StoreId, out var stn) && stn.Contains(query, StringComparison.OrdinalIgnoreCase))
                        ).ToList();
                    }

                    sales = sort switch
                    {
                        "По дате (сначала новые)" => sales.OrderByDescending(s => s.DateTime).ToList(),
                        "Сумма чека (по убыванию)" => sales.OrderByDescending(s => s.TotalAmount).ToList(),
                        _ => sales.OrderBy(s => s.Id).ToList()
                    };

                    dataGridViewMain_KVE.DataSource = sales.Select(s => new
                    {
                        НомерЧека = s.Id,
                        ДатаВремя = s.DateTime.ToString("dd.MM.yyyy HH:mm"),
                        Магазин = sMap.TryGetValue(s.StoreId, out var stn) ? stn : s.StoreId.ToString(),
                        СуммаЧека = s.TotalAmount.ToString("N2") + " ₽"
                    }).ToList();
                    toolStripStatusLabelInfo_KVE.Text = $"Продаж: {sales.Count} | Выручка: {sales.Sum(s => s.TotalAmount):N2} ₽";
                    break;
            }
        }

        private void toolStripButtonAdd_KVE_Click(object? sender, EventArgs e)
        {
            try
            {
                switch (currentSection)
                {
                    case "Owners":
                        int nextOwnerId = ownerService.GetAll().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        using (var dlg = new FormOwnerEdit(null, nextOwnerId))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                ownerService.Add(dlg.ResultOwner);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Stores":
                        var owners = ownerService.GetAll();
                        if (owners.Count == 0)
                        {
                            MessageBox.Show("Сначала добавьте хотя бы одного владельца во вкладке «Владельцы»!", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        int nextStoreId = storeService.GetAll().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        using (var dlg = new FormStoreEdit(owners, null, nextStoreId))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                storeService.Add(dlg.ResultStore);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Suppliers":
                        int nextSupId = supplierService.GetAll().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        using (var dlg = new FormSupplierEdit(null, nextSupId))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                supplierService.Add(dlg.ResultSupplier);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Products":
                        int nextProdId = productService.GetAll().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        using (var dlg = new FormProductEdit(null, nextProdId))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                productService.Add(dlg.ResultProduct);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Stock":
                        var storesForStock = storeService.GetAll();
                        var prodsForStock = productService.GetAll();
                        if (storesForStock.Count == 0 || prodsForStock.Count == 0)
                        {
                            MessageBox.Show("Для добавления остатков нужны хотя бы один магазин и один товар!", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        using (var dlg = new FormStockEdit(storesForStock, prodsForStock, null))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                stockService.AddOrUpdate(dlg.ResultStockItem);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Deliveries":
                        var sups = supplierService.GetAll();
                        var sts = storeService.GetAll();
                        var prs = productService.GetAll();
                        if (sups.Count == 0 || sts.Count == 0 || prs.Count == 0)
                        {
                            MessageBox.Show("Заполните справочники поставщиков, магазинов и товаров перед созданием поставки!", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        int nextDelivId = deliveryService.GetAll().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        int nextDelivItemId = dataService.ReadDeliveryItems().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        using (var dlg = new FormDeliveryEdit(sups, sts, prs, nextDelivId, nextDelivItemId))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                deliveryService.Add(dlg.ResultDelivery, dlg.ResultItems);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Sales":
                        var stsSale = storeService.GetAll();
                        var prsSale = productService.GetAll();
                        if (stsSale.Count == 0 || prsSale.Count == 0)
                        {
                            MessageBox.Show("Нет магазинов или товаров для оформления продажи!", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        int nextSaleId = saleService.GetAll().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        int nextSaleItemId = dataService.ReadSaleItems().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
                        using (var dlg = new FormSaleEdit(stsSale, prsSale, nextSaleId, nextSaleItemId))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                saleService.Add(dlg.ResultSale, dlg.ResultItems);
                                RefreshCurrentSection();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка операции", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripButtonEdit_KVE_Click(object? sender, EventArgs e)
        {
            if (dataGridViewMain_KVE.CurrentRow == null) return;

            try
            {
                switch (currentSection)
                {
                    case "Owners":
                        int ownerId = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
                        var owner = ownerService.GetById(ownerId);
                        if (owner == null) return;
                        using (var dlg = new FormOwnerEdit(owner))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                ownerService.Update(dlg.ResultOwner);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Stores":
                        int storeId = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
                        var store = storeService.GetById(storeId);
                        if (store == null) return;
                        using (var dlg = new FormStoreEdit(ownerService.GetAll(), store))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                storeService.Update(dlg.ResultStore);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Suppliers":
                        int supId = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
                        var sup = supplierService.GetById(supId);
                        if (sup == null) return;
                        using (var dlg = new FormSupplierEdit(sup))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                supplierService.Update(dlg.ResultSupplier);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Products":
                        int prodId = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
                        var prod = productService.GetById(prodId);
                        if (prod == null) return;
                        using (var dlg = new FormProductEdit(prod))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                productService.Update(dlg.ResultProduct);
                                RefreshCurrentSection();
                            }
                        }
                        break;

                    case "Stock":
                        int stId = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
                        int prId = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[2].Value);
                        var stockItem = stockService.GetByStoreAndProduct(stId, prId);
                        if (stockItem == null) return;
                        using (var dlg = new FormStockEdit(storeService.GetAll(), productService.GetAll(), stockItem))
                        {
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                stockService.AddOrUpdate(dlg.ResultStockItem);
                                RefreshCurrentSection();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка редактирования", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripButtonDelete_KVE_Click(object? sender, EventArgs e)
        {
            if (dataGridViewMain_KVE.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
            if (MessageBox.Show($"Удалить запись №{id}?", "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                switch (currentSection)
                {
                    case "Owners": ownerService.Delete(id); break;
                    case "Stores": storeService.Delete(id); break;
                    case "Suppliers": supplierService.Delete(id); break;
                    case "Products": productService.Delete(id); break;
                    case "Deliveries": deliveryService.Delete(id); break;
                }
                RefreshCurrentSection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Невозможно удалить запись", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripButtonComplete_KVE_Click(object? sender, EventArgs e)
        {
            if (dataGridViewMain_KVE.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
            try
            {
                deliveryService.UpdateStatus(id, "Выполнена");
                MessageBox.Show($"Поставка №{id} выполнена, остатки на складе пополнены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshCurrentSection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка статуса", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripButtonCancel_KVE_Click(object? sender, EventArgs e)
        {
            if (dataGridViewMain_KVE.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewMain_KVE.CurrentRow.Cells[0].Value);
            try
            {
                deliveryService.UpdateStatus(id, "Отменена");
                RefreshCurrentSection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка статуса", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridViewMain_KVE_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (currentSection == "Deliveries")
            {
                int id = Convert.ToInt32(dataGridViewMain_KVE.Rows[e.RowIndex].Cells[0].Value);
                var prodMap = productService.GetAll().ToDictionary(p => p.Id, p => p.Name);
                var items = deliveryService.GetItems(id);
                string text = string.Join("\n", items.Select(i =>
                    $"• {(prodMap.TryGetValue(i.ProductId, out var n) ? n : i.ProductId.ToString())}: {i.Quantity} шт. × {i.PurchasePrice:N2} ₽ = {i.Quantity * i.PurchasePrice:N2} ₽"));
                MessageBox.Show(string.IsNullOrEmpty(text) ? "Нет позиций" : text, $"Состав поставки №{id}",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (currentSection == "Sales")
            {
                int id = Convert.ToInt32(dataGridViewMain_KVE.Rows[e.RowIndex].Cells[0].Value);
                var prodMap = productService.GetAll().ToDictionary(p => p.Id, p => p.Name);
                var items = saleService.GetItems(id);
                string text = string.Join("\n", items.Select(i =>
                    $"• {(prodMap.TryGetValue(i.ProductId, out var n) ? n : i.ProductId.ToString())}: {i.Quantity} шт. × {i.UnitPrice:N2} ₽ = {i.LineTotal:N2} ₽"));
                MessageBox.Show(string.IsNullOrEmpty(text) ? "Нет позиций" : text, $"Состав чека №{id}",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                toolStripButtonEdit_KVE_Click(sender, EventArgs.Empty);
            }
        }

        private void BuildDashboardView()
        {
            panelDashboard_KVE.Controls.Clear();

            var layout_KVE = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2
            };
            for (int i = 0; i < 4; i++) layout_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layout_KVE.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            layout_KVE.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout_KVE.Controls.Add(CreateMetricCard("cardStores_KVE", "Магазинов в сети",
                statisticsService.GetStoresCount().ToString(), Color.FromArgb(0, 103, 192)), 0, 0);
            layout_KVE.Controls.Add(CreateMetricCard("cardCapital_KVE", "Общий капитал владельцев",
                $"{statisticsService.GetTotalOwnersCapital():N0} ₽", Color.FromArgb(16, 124, 65)), 1, 0);
            layout_KVE.Controls.Add(CreateMetricCard("cardRevenue_KVE", "Общая выручка от продаж",
                $"{statisticsService.GetTotalSalesRevenue():N0} ₽", Color.FromArgb(107, 70, 193)), 2, 0);
            layout_KVE.Controls.Add(CreateMetricCard("cardAlerts_KVE", "Активных уведомлений",
                notificationService.GetNotificationsCount().ToString(), Color.FromArgb(197, 48, 48)), 3, 0);

            var panelNotices_KVE = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(6, 14, 6, 6),
                Padding = new Padding(16)
            };

            var lblNoticesTitle_KVE = new Label
            {
                Text = "Центр уведомлений и контроля остатков",
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 32
            };

            var listBoxNotices_KVE = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10F)
            };

            var storeMap = storeService.GetAll().ToDictionary(s => s.Id, s => s.Name);
            var prodMap = productService.GetAll().ToDictionary(p => p.Id, p => p.Name);

            foreach (var item in notificationService.GetOutOfStockNotifications())
            {
                string st = storeMap.TryGetValue(item.StoreId, out var sn) ? sn : $"Магазин #{item.StoreId}";
                string pr = prodMap.TryGetValue(item.ProductId, out var pn) ? pn : $"Товар #{item.ProductId}";
                listBoxNotices_KVE.Items.Add($"[НЕТ В НАЛИЧИИ] {st} — товар «{pr}» закончился (остаток: 0).");
            }

            foreach (var item in notificationService.GetLowStockNotifications())
            {
                string st = storeMap.TryGetValue(item.StoreId, out var sn) ? sn : $"Магазин #{item.StoreId}";
                string pr = prodMap.TryGetValue(item.ProductId, out var pn) ? pn : $"Товар #{item.ProductId}";
                listBoxNotices_KVE.Items.Add($"[МАЛО ТОВАРА] {st} — «{pr}»: осталось {item.Quantity} (минимум: {item.MinimumQuantity}).");
            }

            foreach (var item in notificationService.GetExpiringItems())
            {
                string pr = prodMap.TryGetValue(item.ProductId, out var pn) ? pn : $"Товар #{item.ProductId}";
                listBoxNotices_KVE.Items.Add($"[СРОК ГОДНОСТИ] Партия #{item.Id} («{pr}», остаток {item.RemainingQuantity}) истекает {item.ExpirationDate:dd.MM.yyyy}.");
            }

            if (listBoxNotices_KVE.Items.Count == 0)
                listBoxNotices_KVE.Items.Add("Все показатели в норме. Критических уведомлений нет.");

            panelNotices_KVE.Controls.Add(listBoxNotices_KVE);
            panelNotices_KVE.Controls.Add(lblNoticesTitle_KVE);

            layout_KVE.Controls.Add(panelNotices_KVE, 0, 1);
            layout_KVE.SetColumnSpan(panelNotices_KVE, 4);

            panelDashboard_KVE.Controls.Add(layout_KVE);
            toolStripStatusLabelInfo_KVE.Text = $"Папка базы данных CSV: {dataService.DataDirectory}";
        }

        private void BuildStatisticsView()
        {
            panelStatsView_KVE.Controls.Clear();

            var mainLayout_KVE = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            mainLayout_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainLayout_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainLayout_KVE.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
            mainLayout_KVE.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var textStatsOwners_KVE =
                $"Количество владельцев: {statisticsService.GetOwnersCount()}\n" +
                $"Суммарный капитал: {statisticsService.GetTotalOwnersCapital():N2} ₽\n" +
                $"Средний капитал: {statisticsService.GetAverageOwnersCapital():N2} ₽\n" +
                $"Минимальный капитал: {statisticsService.GetMinOwnersCapital():N2} ₽\n" +
                $"Максимальный капитал: {statisticsService.GetMaxOwnersCapital():N2} ₽";

            var textStatsFinance_KVE =
                $"Всего поставок: {statisticsService.GetDeliveriesCount()} (на сумму {statisticsService.GetTotalDeliveriesCost():N2} ₽)\n" +
                $"Средняя стоимость поставки: {statisticsService.GetAverageDeliveryCost():N2} ₽\n" +
                $"Мин. / Макс. поставка: {statisticsService.GetMinDeliveryCost():N2} ₽ / {statisticsService.GetMaxDeliveryCost():N2} ₽\n" +
                $"Всего продаж: {statisticsService.GetSalesCount()} (выручка {statisticsService.GetTotalSalesRevenue():N2} ₽)\n" +
                $"Средний чек: {statisticsService.GetAverageSaleAmount():N2} ₽";

            mainLayout_KVE.Controls.Add(CreateStatsBlock("Статистика по владельцам", textStatsOwners_KVE), 0, 0);
            mainLayout_KVE.Controls.Add(CreateStatsBlock("Финансовая статистика поставок и продаж", textStatsFinance_KVE), 1, 0);

            var chartDeliveries_KVE = new ChartPanel { Dock = DockStyle.Fill, Margin = new Padding(6) };
            chartDeliveries_KVE.SetData("Стоимость поставок по магазинам (₽)",
                statisticsService.GetDeliveriesCostByStore(), Color.FromArgb(0, 103, 192));

            var chartSales_KVE = new ChartPanel { Dock = DockStyle.Fill, Margin = new Padding(6) };
            chartSales_KVE.SetData("Выручка от продаж по магазинам (₽)",
                statisticsService.GetSalesRevenueByStore(), Color.FromArgb(16, 124, 65));

            mainLayout_KVE.Controls.Add(chartDeliveries_KVE, 0, 1);
            mainLayout_KVE.Controls.Add(chartSales_KVE, 1, 1);

            panelStatsView_KVE.Controls.Add(mainLayout_KVE);
            toolStripStatusLabelInfo_KVE.Text = "Статистика и графики актуальны на " + DateTime.Now.ToString("HH:mm:ss");
        }

        private static Panel CreateMetricCard(string name, string title, string value, Color accentColor)
        {
            var card = new Panel
            {
                Name = name,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(6),
                Padding = new Padding(14)
            };

            var stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accentColor };
            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(100, 105, 115),
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(18, 14),
                AutoSize = true
            };
            var lblVal = new Label
            {
                Text = value,
                ForeColor = Color.FromArgb(24, 24, 27),
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                Location = new Point(18, 46),
                AutoSize = true
            };

            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);
            return card;
        }

        private static Panel CreateStatsBlock(string title, string body)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(6),
                Padding = new Padding(16)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 103, 192),
                Dock = DockStyle.Top,
                Height = 30
            };

            var lblBody = new Label
            {
                Text = body,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(32, 32, 32),
                Dock = DockStyle.Fill
            };

            panel.Controls.Add(lblBody);
            panel.Controls.Add(lblTitle);
            return panel;
        }

        private void toolStripMenuItemOpenFolder_KVE_Click(object? sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = dataService.DataDirectory,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть папку: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItemExportCsv_KVE_Click(object? sender, EventArgs e)
        {
            if (!dataGridViewMain_KVE.Visible || dataGridViewMain_KVE.Rows.Count == 0)
            {
                MessageBox.Show("Откройте раздел с непустой таблицей для экспорта.", "Экспорт CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = $"{currentSection}_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                var sb = new StringBuilder();
                var headers = dataGridViewMain_KVE.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
                sb.AppendLine(string.Join(";", headers));

                foreach (DataGridViewRow row in dataGridViewMain_KVE.Rows)
                {
                    var cells = row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? "");
                    sb.AppendLine(string.Join(";", cells));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Таблица успешно экспортирована в CSV!", "Экспорт завершён",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripMenuItemGuide_KVE_Click(object? sender, EventArgs e)
        {
            using var guide = new FormGuide();
            guide.ShowDialog(this);
        }

        private void toolStripMenuItemAbout_KVE_Click(object? sender, EventArgs e)
        {
            using var about = new FormAbout();
            about.ShowDialog(this);
        }
    }
}
