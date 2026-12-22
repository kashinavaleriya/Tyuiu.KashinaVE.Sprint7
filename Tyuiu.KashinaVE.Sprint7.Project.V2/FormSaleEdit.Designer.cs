namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormSaleEdit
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
            labelStore_KVE = new Label();
            comboBoxStore_KVE = new ComboBox();
            groupBoxAddItem_KVE = new GroupBox();
            labelProduct_KVE = new Label();
            comboBoxProduct_KVE = new ComboBox();
            labelQty_KVE = new Label();
            numericUpDownQty_KVE = new NumericUpDown();
            buttonAddItem_KVE = new Button();
            buttonRemoveItem_KVE = new Button();
            dataGridViewItems_KVE = new DataGridView();
            panelBottom_KVE = new Panel();
            labelTotal_KVE = new Label();
            buttonSave_KVE = new Button();
            buttonCancel_KVE = new Button();
            toolTipSale_KVE = new ToolTip(components);
            panelTop_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).BeginInit();
            groupBoxAddItem_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQty_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems_KVE).BeginInit();
            panelBottom_KVE.SuspendLayout();
            SuspendLayout();

            panelTop_KVE.Controls.Add(comboBoxStore_KVE);
            panelTop_KVE.Controls.Add(labelStore_KVE);
            panelTop_KVE.Controls.Add(numericUpDownId_KVE);
            panelTop_KVE.Controls.Add(labelId_KVE);
            panelTop_KVE.Dock = DockStyle.Top;
            panelTop_KVE.Name = "panelTop_KVE";
            panelTop_KVE.Size = new Size(700, 52);

            labelId_KVE.AutoSize = true;
            labelId_KVE.Location = new Point(16, 16);
            labelId_KVE.Name = "labelId_KVE";
            labelId_KVE.Text = "№ чека:";

            numericUpDownId_KVE.Location = new Point(80, 13);
            numericUpDownId_KVE.Maximum = 999999;
            numericUpDownId_KVE.Minimum = 1;
            numericUpDownId_KVE.Name = "numericUpDownId_KVE";
            numericUpDownId_KVE.Size = new Size(95, 25);
            toolTipSale_KVE.SetToolTip(numericUpDownId_KVE, "Уникальный номер продажи");

            labelStore_KVE.AutoSize = true;
            labelStore_KVE.Location = new Point(195, 16);
            labelStore_KVE.Name = "labelStore_KVE";
            labelStore_KVE.Text = "Магазин:";

            comboBoxStore_KVE.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxStore_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStore_KVE.Location = new Point(265, 13);
            comboBoxStore_KVE.Name = "comboBoxStore_KVE";
            comboBoxStore_KVE.Size = new Size(419, 25);
            toolTipSale_KVE.SetToolTip(comboBoxStore_KVE, "Магазин, со склада которого списывается товар");

            groupBoxAddItem_KVE.Controls.Add(buttonRemoveItem_KVE);
            groupBoxAddItem_KVE.Controls.Add(buttonAddItem_KVE);
            groupBoxAddItem_KVE.Controls.Add(numericUpDownQty_KVE);
            groupBoxAddItem_KVE.Controls.Add(labelQty_KVE);
            groupBoxAddItem_KVE.Controls.Add(comboBoxProduct_KVE);
            groupBoxAddItem_KVE.Controls.Add(labelProduct_KVE);
            groupBoxAddItem_KVE.Dock = DockStyle.Top;
            groupBoxAddItem_KVE.Name = "groupBoxAddItem_KVE";
            groupBoxAddItem_KVE.Size = new Size(700, 68);
            groupBoxAddItem_KVE.Text = "Добавить товар в чек";

            labelProduct_KVE.AutoSize = true;
            labelProduct_KVE.Location = new Point(16, 30);
            labelProduct_KVE.Name = "labelProduct_KVE";
            labelProduct_KVE.Text = "Товар:";

            comboBoxProduct_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProduct_KVE.Location = new Point(68, 27);
            comboBoxProduct_KVE.Name = "comboBoxProduct_KVE";
            comboBoxProduct_KVE.Size = new Size(255, 25);
            toolTipSale_KVE.SetToolTip(comboBoxProduct_KVE, "Выберите продаваемый товар");

            labelQty_KVE.AutoSize = true;
            labelQty_KVE.Location = new Point(335, 30);
            labelQty_KVE.Name = "labelQty_KVE";
            labelQty_KVE.Text = "Кол-во:";

            numericUpDownQty_KVE.DecimalPlaces = 2;
            numericUpDownQty_KVE.Location = new Point(392, 27);
            numericUpDownQty_KVE.Maximum = 100000M;
            numericUpDownQty_KVE.Minimum = 0.01M;
            numericUpDownQty_KVE.Name = "numericUpDownQty_KVE";
            numericUpDownQty_KVE.Size = new Size(80, 25);
            numericUpDownQty_KVE.Value = 1M;
            toolTipSale_KVE.SetToolTip(numericUpDownQty_KVE, "Количество единиц товара");

            buttonAddItem_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonAddItem_KVE.FlatAppearance.BorderSize = 0;
            buttonAddItem_KVE.FlatStyle = FlatStyle.Flat;
            buttonAddItem_KVE.ForeColor = Color.White;
            buttonAddItem_KVE.Location = new Point(485, 24);
            buttonAddItem_KVE.Name = "buttonAddItem_KVE";
            buttonAddItem_KVE.Size = new Size(105, 30);
            buttonAddItem_KVE.Text = "+ В чек";
            toolTipSale_KVE.SetToolTip(buttonAddItem_KVE, "Добавить позицию в чек");
            buttonAddItem_KVE.UseVisualStyleBackColor = false;
            buttonAddItem_KVE.Click += buttonAddItem_KVE_Click;

            buttonRemoveItem_KVE.FlatStyle = FlatStyle.Flat;
            buttonRemoveItem_KVE.Location = new Point(596, 24);
            buttonRemoveItem_KVE.Name = "buttonRemoveItem_KVE";
            buttonRemoveItem_KVE.Size = new Size(88, 30);
            buttonRemoveItem_KVE.Text = "Убрать";
            toolTipSale_KVE.SetToolTip(buttonRemoveItem_KVE, "Удалить выбранную строку из чека");
            buttonRemoveItem_KVE.Click += buttonRemoveItem_KVE_Click;

            dataGridViewItems_KVE.AllowUserToAddRows = false;
            dataGridViewItems_KVE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewItems_KVE.BackgroundColor = Color.White;
            dataGridViewItems_KVE.Dock = DockStyle.Fill;
            dataGridViewItems_KVE.Name = "dataGridViewItems_KVE";
            dataGridViewItems_KVE.ReadOnly = true;
            dataGridViewItems_KVE.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            toolTipSale_KVE.SetToolTip(dataGridViewItems_KVE, "Позиции текущего чека");

            panelBottom_KVE.BackColor = Color.FromArgb(243, 244, 246);
            panelBottom_KVE.Controls.Add(buttonCancel_KVE);
            panelBottom_KVE.Controls.Add(buttonSave_KVE);
            panelBottom_KVE.Controls.Add(labelTotal_KVE);
            panelBottom_KVE.Dock = DockStyle.Bottom;
            panelBottom_KVE.Name = "panelBottom_KVE";
            panelBottom_KVE.Size = new Size(700, 54);

            labelTotal_KVE.AutoSize = true;
            labelTotal_KVE.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            labelTotal_KVE.Location = new Point(16, 17);
            labelTotal_KVE.Name = "labelTotal_KVE";
            labelTotal_KVE.Text = "Итого к оплате: 0,00 ₽";

            buttonSave_KVE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave_KVE.BackColor = Color.FromArgb(16, 124, 65);
            buttonSave_KVE.FlatAppearance.BorderSize = 0;
            buttonSave_KVE.FlatStyle = FlatStyle.Flat;
            buttonSave_KVE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            buttonSave_KVE.ForeColor = Color.White;
            buttonSave_KVE.Location = new Point(445, 11);
            buttonSave_KVE.Name = "buttonSave_KVE";
            buttonSave_KVE.Size = new Size(135, 32);
            buttonSave_KVE.Text = "Провести продажу";
            toolTipSale_KVE.SetToolTip(buttonSave_KVE, "Провести продажу и списать товары со склада");
            buttonSave_KVE.UseVisualStyleBackColor = false;
            buttonSave_KVE.Click += buttonSave_KVE_Click;

            buttonCancel_KVE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCancel_KVE.DialogResult = DialogResult.Cancel;
            buttonCancel_KVE.FlatStyle = FlatStyle.Flat;
            buttonCancel_KVE.Location = new Point(588, 11);
            buttonCancel_KVE.Name = "buttonCancel_KVE";
            buttonCancel_KVE.Size = new Size(96, 32);
            buttonCancel_KVE.Text = "Отмена";
            toolTipSale_KVE.SetToolTip(buttonCancel_KVE, "Закрыть без проведения продажи");

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonCancel_KVE;
            ClientSize = new Size(700, 420);
            Controls.Add(dataGridViewItems_KVE);
            Controls.Add(groupBoxAddItem_KVE);
            Controls.Add(panelTop_KVE);
            Controls.Add(panelBottom_KVE);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(700, 380);
            Name = "FormSaleEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Оформление розничной продажи";

            panelTop_KVE.ResumeLayout(false);
            panelTop_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).EndInit();
            groupBoxAddItem_KVE.ResumeLayout(false);
            groupBoxAddItem_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQty_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems_KVE).EndInit();
            panelBottom_KVE.ResumeLayout(false);
            panelBottom_KVE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_KVE;
        private Label labelId_KVE;
        private NumericUpDown numericUpDownId_KVE;
        private Label labelStore_KVE;
        private ComboBox comboBoxStore_KVE;
        private GroupBox groupBoxAddItem_KVE;
        private Label labelProduct_KVE;
        private ComboBox comboBoxProduct_KVE;
        private Label labelQty_KVE;
        private NumericUpDown numericUpDownQty_KVE;
        private Button buttonAddItem_KVE;
        private Button buttonRemoveItem_KVE;
        private DataGridView dataGridViewItems_KVE;
        private Panel panelBottom_KVE;
        private Label labelTotal_KVE;
        private Button buttonSave_KVE;
        private Button buttonCancel_KVE;
        private ToolTip toolTipSale_KVE;
    }
}
