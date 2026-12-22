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
    public partial class FormProductEdit : Form
    {
        public Product ResultProduct { get; private set; } = new();

        public FormProductEdit(Product? existing = null, int nextId = 1)
        {
            InitializeComponent();

            bool isEdit = existing != null;
            Text = isEdit ? "Редактирование товара" : "Новый товар";

            numericUpDownId_KVE.Value = isEdit ? existing!.Id : Math.Max(1, nextId);
            numericUpDownId_KVE.Enabled = !isEdit;

            if (isEdit)
            {
                textBoxName_KVE.Text = existing!.Name;
                textBoxCategory_KVE.Text = existing.Category;
                comboBoxUnit_KVE.Text = existing.Unit;
                numericUpDownPurchase_KVE.Value = existing.PurchasePrice;
                numericUpDownRetail_KVE.Value = existing.RetailPrice;
            }
            else
            {
                comboBoxUnit_KVE.Text = "шт.";
            }
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName_KVE.Text) ||
                string.IsNullOrWhiteSpace(textBoxCategory_KVE.Text) ||
                string.IsNullOrWhiteSpace(comboBoxUnit_KVE.Text))
            {
                MessageBox.Show("Заполните название, категорию и единицу измерения!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultProduct = new Product
            {
                Id = (int)numericUpDownId_KVE.Value,
                Name = textBoxName_KVE.Text.Trim(),
                Category = textBoxCategory_KVE.Text.Trim(),
                Unit = comboBoxUnit_KVE.Text.Trim(),
                PurchasePrice = numericUpDownPurchase_KVE.Value,
                RetailPrice = numericUpDownRetail_KVE.Value
            };
            DialogResult = DialogResult.OK;
        }
    }
}

