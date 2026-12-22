using System;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    public partial class FormSupplierEdit : Form
    {
        public Supplier ResultSupplier { get; private set; } = new();

        public FormSupplierEdit(Supplier? existing = null, int nextId = 1)
        {
            InitializeComponent();

            bool isEdit = existing != null;
            Text = isEdit ? "Редактирование поставщика" : "Новый поставщик";

            numericUpDownId_KVE.Value = isEdit ? existing!.Id : Math.Max(1, nextId);
            numericUpDownId_KVE.Enabled = !isEdit;

            if (isEdit)
            {
                textBoxFullName_KVE.Text = existing!.FullName;
                textBoxAddress_KVE.Text = existing.Address;
                textBoxPhone_KVE.Text = existing.Phone;
            }
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            string supplierName = textBoxFullName_KVE.Text.Trim();
            string address = textBoxAddress_KVE.Text.Trim();
            string phone = textBoxPhone_KVE.Text.Trim();

            if (supplierName.Length < 3 || !supplierName.Any(char.IsLetter))
            {
                MessageBox.Show("Введите корректное ФИО или название поставщика!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxFullName_KVE.Focus();
                return;
            }

            if (address.Length < 5 || !address.Any(char.IsLetter))
            {
                MessageBox.Show("Введите корректный адрес поставщика (минимум 5 символов)!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxAddress_KVE.Focus();
                return;
            }

            int digitCount = phone.Count(char.IsDigit);
            if (digitCount < 6 || digitCount > 15 ||
                !phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == '(' || c == ')' || c == ' '))
            {
                MessageBox.Show("Введите корректный номер телефона (от 6 до 15 цифр, без букв)!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPhone_KVE.Focus();
                return;
            }

            ResultSupplier = new Supplier
            {
                Id = (int)numericUpDownId_KVE.Value,
                FullName = supplierName,
                Address = address,
                Phone = phone
            };
            DialogResult = DialogResult.OK;
        }
    }
}


