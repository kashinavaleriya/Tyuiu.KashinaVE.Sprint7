namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormStockEdit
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
            labelStore_KVE = new Label();
            comboBoxStore_KVE = new ComboBox();
            labelProduct_KVE = new Label();
            comboBoxProduct_KVE = new ComboBox();
            labelQty_KVE = new Label();
            numericUpDownQty_KVE = new NumericUpDown();
            labelMinQty_KVE = new Label();
            numericUpDownMinQty_KVE = new NumericUpDown();
            panelButtons_KVE = new FlowLayoutPanel();
            buttonCancel_KVE = new Button();
            buttonSave_KVE = new Button();
            toolTipStock_KVE = new ToolTip(components);
            tableLayoutPanelMain_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQty_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMinQty_KVE).BeginInit();
            panelButtons_KVE.SuspendLayout();
            SuspendLayout();

            tableLayoutPanelMain_KVE.ColumnCount = 2;
            tableLayoutPanelMain_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tableLayoutPanelMain_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain_KVE.Controls.Add(labelStore_KVE, 0, 0);
            tableLayoutPanelMain_KVE.Controls.Add(comboBoxStore_KVE, 1, 0);
            tableLayoutPanelMain_KVE.Controls.Add(labelProduct_KVE, 0, 1);
            tableLayoutPanelMain_KVE.Controls.Add(comboBoxProduct_KVE, 1, 1);
            tableLayoutPanelMain_KVE.Controls.Add(labelQty_KVE, 0, 2);
            tableLayoutPanelMain_KVE.Controls.Add(numericUpDownQty_KVE, 1, 2);
            tableLayoutPanelMain_KVE.Controls.Add(labelMinQty_KVE, 0, 3);
            tableLayoutPanelMain_KVE.Controls.Add(numericUpDownMinQty_KVE, 1, 3);
            tableLayoutPanelMain_KVE.Controls.Add(panelButtons_KVE, 0, 4);
            tableLayoutPanelMain_KVE.Dock = DockStyle.Fill;
            tableLayoutPanelMain_KVE.Name = "tableLayoutPanelMain_KVE";
            tableLayoutPanelMain_KVE.Padding = new Padding(20);
            tableLayoutPanelMain_KVE.RowCount = 5;
            for (int i = 0; i < 4; i++) tableLayoutPanelMain_KVE.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutPanelMain_KVE.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            labelStore_KVE.Dock = DockStyle.Fill;
            labelStore_KVE.Name = "labelStore_KVE";
            labelStore_KVE.Text = "Магазин:";
            labelStore_KVE.TextAlign = ContentAlignment.MiddleLeft;

            comboBoxStore_KVE.Dock = DockStyle.Fill;
            comboBoxStore_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStore_KVE.Name = "comboBoxStore_KVE";
            toolTipStock_KVE.SetToolTip(comboBoxStore_KVE, "Выберите магазин");

            labelProduct_KVE.Dock = DockStyle.Fill;
            labelProduct_KVE.Name = "labelProduct_KVE";
            labelProduct_KVE.Text = "Товар:";
            labelProduct_KVE.TextAlign = ContentAlignment.MiddleLeft;

            comboBoxProduct_KVE.Dock = DockStyle.Fill;
            comboBoxProduct_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProduct_KVE.Name = "comboBoxProduct_KVE";
            toolTipStock_KVE.SetToolTip(comboBoxProduct_KVE, "Выберите товар из каталога");

            labelQty_KVE.Dock = DockStyle.Fill;
            labelQty_KVE.Name = "labelQty_KVE";
            labelQty_KVE.Text = "Текущий остаток:";
            labelQty_KVE.TextAlign = ContentAlignment.MiddleLeft;

            numericUpDownQty_KVE.DecimalPlaces = 2;
            numericUpDownQty_KVE.Dock = DockStyle.Fill;
            numericUpDownQty_KVE.Maximum = 1000000M;
            numericUpDownQty_KVE.Name = "numericUpDownQty_KVE";
            toolTipStock_KVE.SetToolTip(numericUpDownQty_KVE, "Текущий фактический остаток товара");

            labelMinQty_KVE.Dock = DockStyle.Fill;
            labelMinQty_KVE.Name = "labelMinQty_KVE";
            labelMinQty_KVE.Text = "Мин. порог остатка:";
            labelMinQty_KVE.TextAlign = ContentAlignment.MiddleLeft;

            numericUpDownMinQty_KVE.DecimalPlaces = 2;
            numericUpDownMinQty_KVE.Dock = DockStyle.Fill;
            numericUpDownMinQty_KVE.Maximum = 1000000M;
            numericUpDownMinQty_KVE.Name = "numericUpDownMinQty_KVE";
            toolTipStock_KVE.SetToolTip(numericUpDownMinQty_KVE, "Минимальный порог для уведомления о нехватке");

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
            toolTipStock_KVE.SetToolTip(buttonCancel_KVE, "Закрыть без сохранения");

            buttonSave_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonSave_KVE.FlatAppearance.BorderSize = 0;
            buttonSave_KVE.FlatStyle = FlatStyle.Flat;
            buttonSave_KVE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            buttonSave_KVE.ForeColor = Color.White;
            buttonSave_KVE.Name = "buttonSave_KVE";
            buttonSave_KVE.Size = new Size(110, 32);
            buttonSave_KVE.Text = "Сохранить";
            toolTipStock_KVE.SetToolTip(buttonSave_KVE, "Сохранить складской остаток");
            buttonSave_KVE.UseVisualStyleBackColor = false;
            buttonSave_KVE.Click += buttonSave_KVE_Click;

            AcceptButton = buttonSave_KVE;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonCancel_KVE;
            ClientSize = new Size(440, 280);
            Controls.Add(tableLayoutPanelMain_KVE);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormStockEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Складской остаток";

            tableLayoutPanelMain_KVE.ResumeLayout(false);
            tableLayoutPanelMain_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQty_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMinQty_KVE).EndInit();
            panelButtons_KVE.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelMain_KVE;
        private Label labelStore_KVE;
        private ComboBox comboBoxStore_KVE;
        private Label labelProduct_KVE;
        private ComboBox comboBoxProduct_KVE;
        private Label labelQty_KVE;
        private NumericUpDown numericUpDownQty_KVE;
        private Label labelMinQty_KVE;
        private NumericUpDown numericUpDownMinQty_KVE;
        private FlowLayoutPanel panelButtons_KVE;
        private Button buttonCancel_KVE;
        private Button buttonSave_KVE;
        private ToolTip toolTipStock_KVE;
    }
}
