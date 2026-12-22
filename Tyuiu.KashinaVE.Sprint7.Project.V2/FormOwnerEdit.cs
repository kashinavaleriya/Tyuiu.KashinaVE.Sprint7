using System;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    public partial class FormOwnerEdit : Form
    {
        public Owner ResultOwner { get; private set; } = new();

        public FormOwnerEdit(Owner? existing = null, int nextId = 1)
        {
            InitializeComponent();

            bool isEdit = existing != null;
            Text = isEdit ? "Редактирование владельца" : "Новый владелец";

            numericUpDownId_KVE.Value = isEdit ? existing!.Id : Math.Max(1, nextId);
            numericUpDownId_KVE.Enabled = !isEdit;

            if (isEdit)
            {
                textBoxFullName_KVE.Text = existing!.FullName;
                textBoxAddress_KVE.Text = existing.Address;
                textBoxPhone_KVE.Text = existing.Phone;
                numericUpDownCapital_KVE.Value = existing.Capital;
            }
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            string fullName = textBoxFullName_KVE.Text.Trim();
            string address = textBoxAddress_KVE.Text.Trim();
            string phone = textBoxPhone_KVE.Text.Trim();

            if (fullName.Length < 5 || !fullName.Contains(' ') ||
                !fullName.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '.'))
            {
                MessageBox.Show("Введите корректное ФИО (минимум фамилию и имя, только буквы)!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxFullName_KVE.Focus();
                return;
            }

            if (address.Length < 5 || !address.Any(char.IsLetter))
            {
                MessageBox.Show("Введите корректный адрес (минимум 5 символов)!", "Ошибка ввода",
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

            if (numericUpDownCapital_KVE.Value <= 0)
            {
                MessageBox.Show("Капитал владельца должен быть больше 0 ₽!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDownCapital_KVE.Focus();
                return;
            }

            ResultOwner = new Owner
            {
                Id = (int)numericUpDownId_KVE.Value,
                FullName = fullName,
                Address = address,
                Phone = phone,
                Capital = numericUpDownCapital_KVE.Value
            };
            DialogResult = DialogResult.OK;
        }
    }
}


