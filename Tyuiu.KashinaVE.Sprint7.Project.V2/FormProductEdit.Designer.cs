namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormProductEdit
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
            tableLayoutPanelMain_KVE = new TableLayoutPanel();
            labelId_KVE = new Label();
            numericUpDownId_KVE = new NumericUpDown();
            labelName_KVE = new Label();
            textBoxName_KVE = new TextBox();
            labelCategory_KVE = new Label();
            textBoxCategory_KVE = new TextBox();
            labelUnit_KVE = new Label();
            comboBoxUnit_KVE = new ComboBox();
            labelPurchase_KVE = new Label();
            numericUpDownPurchase_KVE = new NumericUpDown();
            labelRetail_KVE = new Label();
            numericUpDownRetail_KVE = new NumericUpDown();
            panelButtons_KVE = new FlowLayoutPanel();
            buttonCancel_KVE = new Button();
            buttonSave_KVE = new Button();
            toolTipProduct_KVE = new ToolTip(components);
            tableLayoutPanelMain_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPurchase_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRetail_KVE).BeginInit();
            panelButtons_KVE.SuspendLayout();
            SuspendLayout();

            tableLayoutPanelMain_KVE.ColumnCount = 2;
            tableLayoutPanelMain_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
            tableLayoutPanelMain_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain_KVE.Controls.Add(labelId_KVE, 0, 0);
            tableLayoutPanelMain_KVE.Controls.Add(numericUpDownId_KVE, 1, 0);
            tableLayoutPanelMain_KVE.Controls.Add(labelName_KVE, 0, 1);
            tableLayoutPanelMain_KVE.Controls.Add(textBoxName_KVE, 1, 1);
            tableLayoutPanelMain_KVE.Controls.Add(labelCategory_KVE, 0, 2);
            tableLayoutPanelMain_KVE.Controls.Add(textBoxCategory_KVE, 1, 2);
            tableLayoutPanelMain_KVE.Controls.Add(labelUnit_KVE, 0, 3);
            tableLayoutPanelMain_KVE.Controls.Add(comboBoxUnit_KVE, 1, 3);
            tableLayoutPanelMain_KVE.Controls.Add(labelPurchase_KVE, 0, 4);
            tableLayoutPanelMain_KVE.Controls.Add(numericUpDownPurchase_KVE, 1, 4);
            tableLayoutPanelMain_KVE.Controls.Add(labelRetail_KVE, 0, 5);
            tableLayoutPanelMain_KVE.Controls.Add(numericUpDownRetail_KVE, 1, 5);
            tableLayoutPanelMain_KVE.Controls.Add(panelButtons_KVE, 0, 6);
            tableLayoutPanelMain_KVE.Dock = DockStyle.Fill;
            tableLayoutPanelMain_KVE.Name = "tableLayoutPanelMain_KVE";
            tableLayoutPanelMain_KVE.Padding = new Padding(20);
            tableLayoutPanelMain_KVE.RowCount = 7;
            for (int i = 0; i < 6; i++) tableLayoutPanelMain_KVE.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutPanelMain_KVE.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            labelId_KVE.Dock = DockStyle.Fill;
            labelId_KVE.Name = "labelId_KVE";
            labelId_KVE.Text = "Номер:";
            labelId_KVE.TextAlign = ContentAlignment.MiddleLeft;

            numericUpDownId_KVE.Dock = DockStyle.Fill;
            numericUpDownId_KVE.Maximum = 999999;
            numericUpDownId_KVE.Minimum = 1;
            numericUpDownId_KVE.Name = "numericUpDownId_KVE";
            toolTipProduct_KVE.SetToolTip(numericUpDownId_KVE, "Уникальный артикул/номер товара");

            labelName_KVE.Dock = DockStyle.Fill;
            labelName_KVE.Name = "labelName_KVE";
            labelName_KVE.Text = "Название:";
            labelName_KVE.TextAlign = ContentAlignment.MiddleLeft;

            textBoxName_KVE.Dock = DockStyle.Fill;
            textBoxName_KVE.Name = "textBoxName_KVE";
            toolTipProduct_KVE.SetToolTip(textBoxName_KVE, "Наименование товара");

            labelCategory_KVE.Dock = DockStyle.Fill;
            labelCategory_KVE.Name = "labelCategory_KVE";
            labelCategory_KVE.Text = "Категория:";
            labelCategory_KVE.TextAlign = ContentAlignment.MiddleLeft;

            textBoxCategory_KVE.Dock = DockStyle.Fill;
            textBoxCategory_KVE.Name = "textBoxCategory_KVE";
            toolTipProduct_KVE.SetToolTip(textBoxCategory_KVE, "Товарная категория (например: Молочные, Бакалея)");

            labelUnit_KVE.Dock = DockStyle.Fill;
            labelUnit_KVE.Name = "labelUnit_KVE";
            labelUnit_KVE.Text = "Ед. измерения:";
            labelUnit_KVE.TextAlign = ContentAlignment.MiddleLeft;

            comboBoxUnit_KVE.Dock = DockStyle.Fill;
            comboBoxUnit_KVE.Items.AddRange(new object[] { "шт.", "кг", "л", "уп.", "г" });
            comboBoxUnit_KVE.Name = "comboBoxUnit_KVE";
            toolTipProduct_KVE.SetToolTip(comboBoxUnit_KVE, "Единица измерения товара");

            labelPurchase_KVE.Dock = DockStyle.Fill;
            labelPurchase_KVE.Name = "labelPurchase_KVE";
            labelPurchase_KVE.Text = "Закупочная цена (₽):";
            labelPurchase_KVE.TextAlign = ContentAlignment.MiddleLeft;

            numericUpDownPurchase_KVE.DecimalPlaces = 2;
            numericUpDownPurchase_KVE.Dock = DockStyle.Fill;
            numericUpDownPurchase_KVE.Maximum = 10000000M;
            numericUpDownPurchase_KVE.Name = "numericUpDownPurchase_KVE";
            toolTipProduct_KVE.SetToolTip(numericUpDownPurchase_KVE, "Закупочная цена за единицу (₽)");

            labelRetail_KVE.Dock = DockStyle.Fill;
            labelRetail_KVE.Name = "labelRetail_KVE";
            labelRetail_KVE.Text = "Розничная цена (₽):";
            labelRetail_KVE.TextAlign = ContentAlignment.MiddleLeft;

            numericUpDownRetail_KVE.DecimalPlaces = 2;
            numericUpDownRetail_KVE.Dock = DockStyle.Fill;
            numericUpDownRetail_KVE.Maximum = 10000000M;
            numericUpDownRetail_KVE.Name = "numericUpDownRetail_KVE";
            toolTipProduct_KVE.SetToolTip(numericUpDownRetail_KVE, "Розничная цена продажи за единицу (₽)");

            tableLayoutPanelMain_KVE.SetColumnSpan(panelButtons_KVE, 2);
            panelButtons_KVE.Controls.Add(buttonCancel_KVE);
            panelButtons_KVE.Controls.Add(buttonSave_KVE);
            panelButtons_KVE.Dock = DockStyle.Fill;
            panelButtons_KVE.FlowDirection = FlowDirection.RightToLeft;
            panelButtons_KVE.Name = "panelButtons_KVE";
            panelButtons_KVE.Padding = new Padding(0, 8, 0, 0);

            buttonCancel_KVE.DialogResult = DialogResult.Cancel;
            buttonCancel_KVE.FlatStyle = FlatStyle.Flat;
            buttonCancel_KVE.Name = "buttonCancel_KVE";
            buttonCancel_KVE.Size = new Size(100, 32);
            buttonCancel_KVE.Text = "Отмена";
            toolTipProduct_KVE.SetToolTip(buttonCancel_KVE, "Закрыть без сохранения");

            buttonSave_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonSave_KVE.FlatAppearance.BorderSize = 0;
            buttonSave_KVE.FlatStyle = FlatStyle.Flat;
            buttonSave_KVE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            buttonSave_KVE.ForeColor = Color.White;
            buttonSave_KVE.Name = "buttonSave_KVE";
            buttonSave_KVE.Size = new Size(110, 32);
            buttonSave_KVE.Text = "Сохранить";
            toolTipProduct_KVE.SetToolTip(buttonSave_KVE, "Сохранить карточку товара");
            buttonSave_KVE.UseVisualStyleBackColor = false;
            buttonSave_KVE.Click += buttonSave_KVE_Click;

            AcceptButton = buttonSave_KVE;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonCancel_KVE;
            ClientSize = new Size(440, 360);
            Controls.Add(tableLayoutPanelMain_KVE);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProductEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Товар";

            tableLayoutPanelMain_KVE.ResumeLayout(false);
            tableLayoutPanelMain_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPurchase_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRetail_KVE).EndInit();
            panelButtons_KVE.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelMain_KVE;
        private Label labelId_KVE;
        private NumericUpDown numericUpDownId_KVE;
        private Label labelName_KVE;
        private TextBox textBoxName_KVE;
        private Label labelCategory_KVE;
        private TextBox textBoxCategory_KVE;
        private Label labelUnit_KVE;
        private ComboBox comboBoxUnit_KVE;
        private Label labelPurchase_KVE;
        private NumericUpDown numericUpDownPurchase_KVE;
        private Label labelRetail_KVE;
        private NumericUpDown numericUpDownRetail_KVE;
        private FlowLayoutPanel panelButtons_KVE;
        private Button buttonCancel_KVE;
        private Button buttonSave_KVE;
        private ToolTip toolTipProduct_KVE;
    }
}
