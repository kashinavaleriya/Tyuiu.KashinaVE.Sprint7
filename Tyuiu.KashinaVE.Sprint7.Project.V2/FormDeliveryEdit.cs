using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    public partial class FormDeliveryEdit : Form
    {
        private readonly List<Product> productsList;
        private int nextItemId;

        public Delivery ResultDelivery { get; private set; } = new();
        public List<DeliveryItem> ResultItems { get; private set; } = new();

        public FormDeliveryEdit(List<Supplier> suppliers, List<Store> stores, List<Product> products, int nextDeliveryId, int startItemId)
        {
            InitializeComponent();

            productsList = products;
            nextItemId = Math.Max(1, startItemId);

            numericUpDownId_KVE.Value = Math.Max(1, nextDeliveryId);
            dateTimePickerDate_KVE.Value = DateTime.Now;
            dateTimePickerExpire_KVE.Value = DateTime.Today.AddMonths(3);

            comboBoxSupplier_KVE.DataSource = suppliers.Select(s => new { s.Id, Display = $"{s.Id} — {s.FullName}" }).ToList();
            comboBoxSupplier_KVE.DisplayMember = "Display";
            comboBoxSupplier_KVE.ValueMember = "Id";

            comboBoxStore_KVE.DataSource = stores.Select(s => new { s.Id, Display = $"{s.Id} — {s.Name}" }).ToList();
            comboBoxStore_KVE.DisplayMember = "Display";
            comboBoxStore_KVE.ValueMember = "Id";

            comboBoxProduct_KVE.DataSource = products.Select(p => new { p.Id, Display = $"{p.Id} — {p.Name} ({p.Unit})" }).ToList();
            comboBoxProduct_KVE.DisplayMember = "Display";
            comboBoxProduct_KVE.ValueMember = "Id";

            if (products.Count > 0)
                numericUpDownPrice_KVE.Value = products[0].PurchasePrice;

            SetupGrid();
        }

        private void SetupGrid()
        {
            dataGridViewItems_KVE.Columns.Add("colItemId_KVE", "№ поз.");
            dataGridViewItems_KVE.Columns.Add("colProduct_KVE", "Товар");
            dataGridViewItems_KVE.Columns.Add("colQty_KVE", "Кол-во");
            dataGridViewItems_KVE.Columns.Add("colPrice_KVE", "Закуп. цена (₽)");
            dataGridViewItems_KVE.Columns.Add("colSum_KVE", "Сумма (₽)");
            dataGridViewItems_KVE.Columns.Add("colExpire_KVE", "Срок годности");
        }

        private void comboBoxProduct_KVE_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxProduct_KVE.SelectedValue is int prodId)
            {
                var prod = productsList.FirstOrDefault(p => p.Id == prodId);
                if (prod != null) numericUpDownPrice_KVE.Value = prod.PurchasePrice;
            }
        }

        private void buttonAddItem_KVE_Click(object sender, EventArgs e)
        {
            if (comboBoxProduct_KVE.SelectedValue == null) return;
            int prodId = (int)comboBoxProduct_KVE.SelectedValue;
            var prod = productsList.First(p => p.Id == prodId);

            decimal qty = numericUpDownQty_KVE.Value;
            decimal price = numericUpDownPrice_KVE.Value;
            DateTime? expDate = checkBoxHasExpire_KVE.Checked ? dateTimePickerExpire_KVE.Value.Date : null;

            var item = new DeliveryItem
            {
                Id = nextItemId++,
                DeliveryId = (int)numericUpDownId_KVE.Value,
                ProductId = prodId,
                Quantity = qty,
                PurchasePrice = price,
                ExpirationDate = expDate
            };

            ResultItems.Add(item);
            dataGridViewItems_KVE.Rows.Add(
                item.Id,
                prod.Name,
                qty.ToString("N2"),
                price.ToString("N2"),
                (qty * price).ToString("N2"),
                expDate.HasValue ? expDate.Value.ToString("dd.MM.yyyy") : "Без срока");

            UpdateTotalLabel();
        }

        private void buttonRemoveItem_KVE_Click(object sender, EventArgs e)
        {
            if (dataGridViewItems_KVE.CurrentRow == null) return;
            int idx = dataGridViewItems_KVE.CurrentRow.Index;
            if (idx >= 0 && idx < ResultItems.Count)
            {
                ResultItems.RemoveAt(idx);
                dataGridViewItems_KVE.Rows.RemoveAt(idx);
                UpdateTotalLabel();
            }
        }

        private void UpdateTotalLabel()
        {
            decimal total = ResultItems.Sum(i => i.Quantity * i.PurchasePrice);
            labelTotal_KVE.Text = $"Итого по поставке: {total:N2} ₽";
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            if (comboBoxSupplier_KVE.SelectedValue == null || comboBoxStore_KVE.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика и магазин!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ResultItems.Count == 0)
            {
                MessageBox.Show("Добавьте в поставку хотя бы один товар!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultDelivery = new Delivery
            {
                Id = (int)numericUpDownId_KVE.Value,
                Date = dateTimePickerDate_KVE.Value,
                SupplierId = (int)comboBoxSupplier_KVE.SelectedValue,
                StoreId = (int)comboBoxStore_KVE.SelectedValue,
                Status = "Ожидается"
            };
            DialogResult = DialogResult.OK;
        }
    }
}

