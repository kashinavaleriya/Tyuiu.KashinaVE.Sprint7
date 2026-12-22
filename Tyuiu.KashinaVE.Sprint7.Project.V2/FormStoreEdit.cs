using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    public partial class FormStoreEdit : Form
    {
        public Store ResultStore { get; private set; } = new();

        public FormStoreEdit(List<Owner> owners, Store? existing = null, int nextId = 1)
        {
            InitializeComponent();

            bool isEdit = existing != null;
            Text = isEdit ? "Редактирование магазина" : "Новый магазин";

            numericUpDownId_KVE.Value = isEdit ? existing!.Id : Math.Max(1, nextId);
            numericUpDownId_KVE.Enabled = !isEdit;

            comboBoxOwner_KVE.DataSource = owners
                .Select(o => new { o.Id, Display = $"{o.Id} — {o.FullName}" })
                .ToList();
            comboBoxOwner_KVE.DisplayMember = "Display";
            comboBoxOwner_KVE.ValueMember = "Id";

            if (isEdit)
            {
                textBoxName_KVE.Text = existing!.Name;
                textBoxAddress_KVE.Text = existing.Address;
                textBoxPhone_KVE.Text = existing.Phone;
                if (owners.Any(o => o.Id == existing.OwnerId))
                    comboBoxOwner_KVE.SelectedValue = existing.OwnerId;
            }
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            if (comboBoxOwner_KVE.SelectedValue == null)
            {
                MessageBox.Show("Сначала добавьте хотя бы одного владельца!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string storeName = textBoxName_KVE.Text.Trim();
            string address = textBoxAddress_KVE.Text.Trim();
            string phone = textBoxPhone_KVE.Text.Trim();

            if (storeName.Length < 3 || !storeName.Any(char.IsLetter))
            {
                MessageBox.Show("Введите корректное название магазина!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName_KVE.Focus();
                return;
            }

            if (address.Length < 5 || !address.Any(char.IsLetter))
            {
                MessageBox.Show("Введите корректный адрес магазина (минимум 5 символов)!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxAddress_KVE.Focus();
                return;
            }

            int digitCount = phone.Count(char.IsDigit);
            if (digitCount < 6 || digitCount > 15 ||
                !phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == '(' || c == ')' || c == ' '))
            {
                MessageBox.Show("Введите корректный номер телефона магазина (от 6 до 15 цифр, без букв)!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPhone_KVE.Focus();
                return;
            }

            ResultStore = new Store
            {
                Id = (int)numericUpDownId_KVE.Value,
                Name = storeName,
                Address = address,
                Phone = phone,
                OwnerId = (int)comboBoxOwner_KVE.SelectedValue
            };
            DialogResult = DialogResult.OK;
        }
    }
}

