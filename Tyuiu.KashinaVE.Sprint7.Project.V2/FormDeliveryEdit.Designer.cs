namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormDeliveryEdit
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelTop_KVE = new Panel();
            labelId_KVE = new Label();
            numericUpDownId_KVE = new NumericUpDown();
            labelDate_KVE = new Label();
            dateTimePickerDate_KVE = new DateTimePicker();
            labelSupplier_KVE = new Label();
            comboBoxSupplier_KVE = new ComboBox();
            labelStore_KVE = new Label();
            comboBoxStore_KVE = new ComboBox();
            groupBoxAddItem_KVE = new GroupBox();
            labelProduct_KVE = new Label();
            comboBoxProduct_KVE = new ComboBox();
            labelQty_KVE = new Label();
            numericUpDownQty_KVE = new NumericUpDown();
            labelPrice_KVE = new Label();
            numericUpDownPrice_KVE = new NumericUpDown();
            checkBoxHasExpire_KVE = new CheckBox();
            dateTimePickerExpire_KVE = new DateTimePicker();
            buttonAddItem_KVE = new Button();
            buttonRemoveItem_KVE = new Button();
            dataGridViewItems_KVE = new DataGridView();
            panelBottom_KVE = new Panel();
            labelTotal_KVE = new Label();
            buttonSave_KVE = new Button();
            buttonCancel_KVE = new Button();
            toolTipDelivery_KVE = new ToolTip(components);
            panelTop_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).BeginInit();
            groupBoxAddItem_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQty_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems_KVE).BeginInit();
            panelBottom_KVE.SuspendLayout();
            SuspendLayout();

            panelTop_KVE.Controls.Add(comboBoxStore_KVE);
            panelTop_KVE.Controls.Add(labelStore_KVE);
            panelTop_KVE.Controls.Add(comboBoxSupplier_KVE);
            panelTop_KVE.Controls.Add(labelSupplier_KVE);
            panelTop_KVE.Controls.Add(dateTimePickerDate_KVE);
            panelTop_KVE.Controls.Add(labelDate_KVE);
            panelTop_KVE.Controls.Add(numericUpDownId_KVE);
            panelTop_KVE.Controls.Add(labelId_KVE);
            panelTop_KVE.Dock = DockStyle.Top;
            panelTop_KVE.Name = "panelTop_KVE";
            panelTop_KVE.Size = new Size(760, 88);

            labelId_KVE.AutoSize = true;
            labelId_KVE.Location = new Point(16, 14);
            labelId_KVE.Name = "labelId_KVE";
            labelId_KVE.Text = "№ поставки:";

            numericUpDownId_KVE.Location = new Point(105, 11);
            numericUpDownId_KVE.Maximum = 999999;
            numericUpDownId_KVE.Minimum = 1;
            numericUpDownId_KVE.Name = "numericUpDownId_KVE";
            numericUpDownId_KVE.Size = new Size(90, 25);
            toolTipDelivery_KVE.SetToolTip(numericUpDownId_KVE, "Уникальный номер накладной поставки");

            labelDate_KVE.AutoSize = true;
            labelDate_KVE.Location = new Point(215, 14);
            labelDate_KVE.Name = "labelDate_KVE";
            labelDate_KVE.Text = "Дата:";

            dateTimePickerDate_KVE.Format = DateTimePickerFormat.Short;
            dateTimePickerDate_KVE.Location = new Point(260, 11);
            dateTimePickerDate_KVE.Name = "dateTimePickerDate_KVE";
            dateTimePickerDate_KVE.Size = new Size(120, 25);
            toolTipDelivery_KVE.SetToolTip(dateTimePickerDate_KVE, "Дата оформления поставки");

            labelSupplier_KVE.AutoSize = true;
            labelSupplier_KVE.Location = new Point(16, 50);
            labelSupplier_KVE.Name = "labelSupplier_KVE";
            labelSupplier_KVE.Text = "Поставщик:";

            comboBoxSupplier_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSupplier_KVE.Location = new Point(105, 47);
            comboBoxSupplier_KVE.Name = "comboBoxSupplier_KVE";
            comboBoxSupplier_KVE.Size = new Size(275, 25);
            toolTipDelivery_KVE.SetToolTip(comboBoxSupplier_KVE, "Выберите поставщика");

            labelStore_KVE.AutoSize = true;
            labelStore_KVE.Location = new Point(400, 50);
            labelStore_KVE.Name = "labelStore_KVE";
            labelStore_KVE.Text = "Магазин:";

            comboBoxStore_KVE.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxStore_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStore_KVE.Location = new Point(470, 47);
            comboBoxStore_KVE.Name = "comboBoxStore_KVE";
            comboBoxStore_KVE.Size = new Size(274, 25);
            toolTipDelivery_KVE.SetToolTip(comboBoxStore_KVE, "Выберите магазин-получатель");

            groupBoxAddItem_KVE.Controls.Add(buttonRemoveItem_KVE);
            groupBoxAddItem_KVE.Controls.Add(buttonAddItem_KVE);
            groupBoxAddItem_KVE.Controls.Add(dateTimePickerExpire_KVE);
            groupBoxAddItem_KVE.Controls.Add(checkBoxHasExpire_KVE);
            groupBoxAddItem_KVE.Controls.Add(numericUpDownPrice_KVE);
            groupBoxAddItem_KVE.Controls.Add(labelPrice_KVE);
            groupBoxAddItem_KVE.Controls.Add(numericUpDownQty_KVE);
            groupBoxAddItem_KVE.Controls.Add(labelQty_KVE);
            groupBoxAddItem_KVE.Controls.Add(comboBoxProduct_KVE);
            groupBoxAddItem_KVE.Controls.Add(labelProduct_KVE);
            groupBoxAddItem_KVE.Dock = DockStyle.Top;
            groupBoxAddItem_KVE.Name = "groupBoxAddItem_KVE";
            groupBoxAddItem_KVE.Size = new Size(760, 96);
            groupBoxAddItem_KVE.Text = "Добавить позицию в поставку";

            labelProduct_KVE.AutoSize = true;
            labelProduct_KVE.Location = new Point(16, 28);
            labelProduct_KVE.Name = "labelProduct_KVE";
            labelProduct_KVE.Text = "Товар:";

            comboBoxProduct_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProduct_KVE.Location = new Point(68, 25);
            comboBoxProduct_KVE.Name = "comboBoxProduct_KVE";
            comboBoxProduct_KVE.Size = new Size(230, 25);
            toolTipDelivery_KVE.SetToolTip(comboBoxProduct_KVE, "Выберите товар из каталога");
            comboBoxProduct_KVE.SelectedIndexChanged += comboBoxProduct_KVE_SelectedIndexChanged;

            labelQty_KVE.AutoSize = true;
            labelQty_KVE.Location = new Point(310, 28);
            labelQty_KVE.Name = "labelQty_KVE";
            labelQty_KVE.Text = "Кол-во:";

            numericUpDownQty_KVE.DecimalPlaces = 2;
            numericUpDownQty_KVE.Location = new Point(368, 25);
            numericUpDownQty_KVE.Maximum = 100000M;
            numericUpDownQty_KVE.Minimum = 0.01M;
            numericUpDownQty_KVE.Name = "numericUpDownQty_KVE";
            numericUpDownQty_KVE.Size = new Size(85, 25);
            numericUpDownQty_KVE.Value = 10M;
            toolTipDelivery_KVE.SetToolTip(numericUpDownQty_KVE, "Количество поставляемого товара");

            labelPrice_KVE.AutoSize = true;
            labelPrice_KVE.Location = new Point(465, 28);
            labelPrice_KVE.Name = "labelPrice_KVE";
            labelPrice_KVE.Text = "Цена (₽):";

            numericUpDownPrice_KVE.DecimalPlaces = 2;
            numericUpDownPrice_KVE.Location = new Point(530, 25);
            numericUpDownPrice_KVE.Maximum = 10000000M;
            numericUpDownPrice_KVE.Name = "numericUpDownPrice_KVE";
            numericUpDownPrice_KVE.Size = new Size(100, 25);
            toolTipDelivery_KVE.SetToolTip(numericUpDownPrice_KVE, "Закупочная цена за единицу");

            checkBoxHasExpire_KVE.AutoSize = true;
            checkBoxHasExpire_KVE.Checked = true;
            checkBoxHasExpire_KVE.CheckState = CheckState.Checked;
            checkBoxHasExpire_KVE.Location = new Point(16, 62);
            checkBoxHasExpire_KVE.Name = "checkBoxHasExpire_KVE";
            checkBoxHasExpire_KVE.Text = "Срок годности до:";
            toolTipDelivery_KVE.SetToolTip(checkBoxHasExpire_KVE, "Указать срок годности партии");

            dateTimePickerExpire_KVE.Format = DateTimePickerFormat.Short;
            dateTimePickerExpire_KVE.Location = new Point(165, 59);
            dateTimePickerExpire_KVE.Name = "dateTimePickerExpire_KVE";
            dateTimePickerExpire_KVE.Size = new Size(133, 25);
            toolTipDelivery_KVE.SetToolTip(dateTimePickerExpire_KVE, "Дата истечения срока годности");

            buttonAddItem_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonAddItem_KVE.FlatAppearance.BorderSize = 0;
            buttonAddItem_KVE.FlatStyle = FlatStyle.Flat;
            buttonAddItem_KVE.ForeColor = Color.White;
            buttonAddItem_KVE.Location = new Point(530, 56);
            buttonAddItem_KVE.Name = "buttonAddItem_KVE";
            buttonAddItem_KVE.Size = new Size(110, 30);
            buttonAddItem_KVE.Text = "+ В список";
            toolTipDelivery_KVE.SetToolTip(buttonAddItem_KVE, "Добавить товар в таблицу поставки");
            buttonAddItem_KVE.UseVisualStyleBackColor = false;
            buttonAddItem_KVE.Click += buttonAddItem_KVE_Click;

            buttonRemoveItem_KVE.FlatStyle = FlatStyle.Flat;
            buttonRemoveItem_KVE.Location = new Point(646, 56);
            buttonRemoveItem_KVE.Name = "buttonRemoveItem_KVE";
            buttonRemoveItem_KVE.Size = new Size(98, 30);
            buttonRemoveItem_KVE.Text = "Убрать";
            toolTipDelivery_KVE.SetToolTip(buttonRemoveItem_KVE, "Удалить выбранную позицию из поставки");
            buttonRemoveItem_KVE.Click += buttonRemoveItem_KVE_Click;

            dataGridViewItems_KVE.AllowUserToAddRows = false;
            dataGridViewItems_KVE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewItems_KVE.BackgroundColor = Color.White;
            dataGridViewItems_KVE.Dock = DockStyle.Fill;
            dataGridViewItems_KVE.Name = "dataGridViewItems_KVE";
            dataGridViewItems_KVE.ReadOnly = true;
            dataGridViewItems_KVE.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            toolTipDelivery_KVE.SetToolTip(dataGridViewItems_KVE, "Список товаров в текущей поставке");

            panelBottom_KVE.BackColor = Color.FromArgb(243, 244, 246);
            panelBottom_KVE.Controls.Add(buttonCancel_KVE);
            panelBottom_KVE.Controls.Add(buttonSave_KVE);
            panelBottom_KVE.Controls.Add(labelTotal_KVE);
            panelBottom_KVE.Dock = DockStyle.Bottom;
            panelBottom_KVE.Name = "panelBottom_KVE";
            panelBottom_KVE.Size = new Size(760, 54);

            labelTotal_KVE.AutoSize = true;
            labelTotal_KVE.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            labelTotal_KVE.Location = new Point(16, 17);
            labelTotal_KVE.Name = "labelTotal_KVE";
            labelTotal_KVE.Text = "Итого по поставке: 0,00 ₽";

            buttonSave_KVE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonSave_KVE.FlatAppearance.BorderSize = 0;
            buttonSave_KVE.FlatStyle = FlatStyle.Flat;
            buttonSave_KVE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            buttonSave_KVE.ForeColor = Color.White;
            buttonSave_KVE.Location = new Point(520, 11);
            buttonSave_KVE.Name = "buttonSave_KVE";
            buttonSave_KVE.Size = new Size(120, 32);
            buttonSave_KVE.Text = "Сохранить";
            toolTipDelivery_KVE.SetToolTip(buttonSave_KVE, "Оформить и сохранить поставку");
            buttonSave_KVE.UseVisualStyleBackColor = false;
            buttonSave_KVE.Click += buttonSave_KVE_Click;

            buttonCancel_KVE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCancel_KVE.DialogResult = DialogResult.Cancel;
            buttonCancel_KVE.FlatStyle = FlatStyle.Flat;
            buttonCancel_KVE.Location = new Point(648, 11);
            buttonCancel_KVE.Name = "buttonCancel_KVE";
            buttonCancel_KVE.Size = new Size(96, 32);
            buttonCancel_KVE.Text = "Отмена";
            toolTipDelivery_KVE.SetToolTip(buttonCancel_KVE, "Закрыть без сохранения");

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonCancel_KVE;
            ClientSize = new Size(760, 460);
            Controls.Add(dataGridViewItems_KVE);
            Controls.Add(groupBoxAddItem_KVE);
            Controls.Add(panelTop_KVE);
            Controls.Add(panelBottom_KVE);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(760, 420);
            Name = "FormDeliveryEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Оформление новой поставки";

            panelTop_KVE.ResumeLayout(false);
            panelTop_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).EndInit();
            groupBoxAddItem_KVE.ResumeLayout(false);
            groupBoxAddItem_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQty_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems_KVE).EndInit();
            panelBottom_KVE.ResumeLayout(false);
            panelBottom_KVE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_KVE;
        private Label labelId_KVE;
        private NumericUpDown numericUpDownId_KVE;
        private Label labelDate_KVE;
        private DateTimePicker dateTimePickerDate_KVE;
        private Label labelSupplier_KVE;
        private ComboBox comboBoxSupplier_KVE;
        private Label labelStore_KVE;
        private ComboBox comboBoxStore_KVE;
        private GroupBox groupBoxAddItem_KVE;
        private Label labelProduct_KVE;
        private ComboBox comboBoxProduct_KVE;
        private Label labelQty_KVE;
        private NumericUpDown numericUpDownQty_KVE;
        private Label labelPrice_KVE;
        private NumericUpDown numericUpDownPrice_KVE;
        private CheckBox checkBoxHasExpire_KVE;
        private DateTimePicker dateTimePickerExpire_KVE;
        private Button buttonAddItem_KVE;
        private Button buttonRemoveItem_KVE;
        private DataGridView dataGridViewItems_KVE;
        private Panel panelBottom_KVE;
        private Label labelTotal_KVE;
        private Button buttonSave_KVE;
        private Button buttonCancel_KVE;
        private ToolTip toolTipDelivery_KVE;
    }
}
