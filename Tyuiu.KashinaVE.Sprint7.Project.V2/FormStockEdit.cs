using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    public partial class FormStockEdit : Form
    {
        public StockItem ResultStockItem { get; private set; } = new();

        public FormStockEdit(List<Store> stores, List<Product> products, StockItem? existing = null)
        {
            InitializeComponent();

            bool isEdit = existing != null;
            Text = isEdit ? "Корректировка остатка на складе" : "Добавление позиции на склад";

            comboBoxStore_KVE.DataSource = stores.Select(s => new { s.Id, Display = $"{s.Id} — {s.Name}" }).ToList();
            comboBoxStore_KVE.DisplayMember = "Display";
            comboBoxStore_KVE.ValueMember = "Id";
            comboBoxStore_KVE.Enabled = !isEdit;

            comboBoxProduct_KVE.DataSource = products.Select(p => new { p.Id, Display = $"{p.Id} — {p.Name}" }).ToList();
            comboBoxProduct_KVE.DisplayMember = "Display";
            comboBoxProduct_KVE.ValueMember = "Id";
            comboBoxProduct_KVE.Enabled = !isEdit;

            if (isEdit)
            {
                comboBoxStore_KVE.SelectedValue = existing!.StoreId;
                comboBoxProduct_KVE.SelectedValue = existing.ProductId;
                numericUpDownQty_KVE.Value = existing.Quantity;
                numericUpDownMinQty_KVE.Value = existing.MinimumQuantity;
            }
            else
            {
                numericUpDownMinQty_KVE.Value = 5M;
            }
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            if (comboBoxStore_KVE.SelectedValue == null || comboBoxProduct_KVE.SelectedValue == null)
            {
                MessageBox.Show("Необходимо выбрать магазин и товар!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultStockItem = new StockItem
            {
                StoreId = (int)comboBoxStore_KVE.SelectedValue,
                ProductId = (int)comboBoxProduct_KVE.SelectedValue,
                Quantity = numericUpDownQty_KVE.Value,
                MinimumQuantity = numericUpDownMinQty_KVE.Value,
                UpdatedAt = DateTime.Now
            };
            DialogResult = DialogResult.OK;
        }
    }
}

