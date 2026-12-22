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
    public partial class FormSaleEdit : Form
    {
        private readonly List<Product> productsList;
        private int nextItemId;

        public Sale ResultSale { get; private set; } = new();
        public List<SaleItem> ResultItems { get; private set; } = new();

        public FormSaleEdit(List<Store> stores, List<Product> products, int nextSaleId, int startItemId)
        {
            InitializeComponent();

            productsList = products;
            nextItemId = Math.Max(1, startItemId);

            numericUpDownId_KVE.Value = Math.Max(1, nextSaleId);

            comboBoxStore_KVE.DataSource = stores.Select(s => new { s.Id, Display = $"{s.Id} — {s.Name}" }).ToList();
            comboBoxStore_KVE.DisplayMember = "Display";
            comboBoxStore_KVE.ValueMember = "Id";

            comboBoxProduct_KVE.DataSource = products
                .Select(p => new { p.Id, Display = $"{p.Id} — {p.Name} ({p.RetailPrice:N2} ₽/{p.Unit})" })
                .ToList();
            comboBoxProduct_KVE.DisplayMember = "Display";
            comboBoxProduct_KVE.ValueMember = "Id";

            SetupGrid();
        }

        private void SetupGrid()
        {
            dataGridViewItems_KVE.Columns.Add("colItemId_KVE", "№ поз.");
            dataGridViewItems_KVE.Columns.Add("colProduct_KVE", "Товар");
            dataGridViewItems_KVE.Columns.Add("colQty_KVE", "Кол-во");
            dataGridViewItems_KVE.Columns.Add("colPrice_KVE", "Розн. цена (₽)");
            dataGridViewItems_KVE.Columns.Add("colSum_KVE", "Сумма (₽)");
        }

        private void buttonAddItem_KVE_Click(object sender, EventArgs e)
        {
            if (comboBoxProduct_KVE.SelectedValue == null) return;
            int prodId = (int)comboBoxProduct_KVE.SelectedValue;
            var prod = productsList.First(p => p.Id == prodId);

            decimal qty = numericUpDownQty_KVE.Value;
            decimal sum = qty * prod.RetailPrice;

            var item = new SaleItem
            {
                Id = nextItemId++,
                SaleId = (int)numericUpDownId_KVE.Value,
                ProductId = prodId,
                Quantity = qty,
                UnitPrice = prod.RetailPrice,
                LineTotal = sum
            };

            ResultItems.Add(item);
            dataGridViewItems_KVE.Rows.Add(
                item.Id,
                prod.Name,
                qty.ToString("N2"),
                prod.RetailPrice.ToString("N2"),
                sum.ToString("N2"));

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
            decimal total = ResultItems.Sum(i => i.LineTotal);
            labelTotal_KVE.Text = $"Итого к оплате: {total:N2} ₽";
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            if (comboBoxStore_KVE.SelectedValue == null)
            {
                MessageBox.Show("Выберите магазин!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ResultItems.Count == 0)
            {
                MessageBox.Show("Добавьте в чек хотя бы один товар!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultSale = new Sale
            {
                Id = (int)numericUpDownId_KVE.Value,
                DateTime = DateTime.Now,
                StoreId = (int)comboBoxStore_KVE.SelectedValue,
                TotalAmount = ResultItems.Sum(i => i.LineTotal)
            };
            DialogResult = DialogResult.OK;
        }
    }
}
