namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormOwnerEdit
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
            labelFullName_KVE = new Label();
            textBoxFullName_KVE = new TextBox();
            labelAddress_KVE = new Label();
            textBoxAddress_KVE = new TextBox();
            labelPhone_KVE = new Label();
            textBoxPhone_KVE = new TextBox();
            labelCapital_KVE = new Label();
            numericUpDownCapital_KVE = new NumericUpDown();
            panelButtons_KVE = new FlowLayoutPanel();
            buttonCancel_KVE = new Button();
            buttonSave_KVE = new Button();
            toolTipOwner_KVE = new ToolTip(components);
            tableLayoutPanelMain_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapital_KVE).BeginInit();
            panelButtons_KVE.SuspendLayout();
            SuspendLayout();

            tableLayoutPanelMain_KVE.ColumnCount = 2;
            tableLayoutPanelMain_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tableLayoutPanelMain_KVE.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain_KVE.Controls.Add(labelId_KVE, 0, 0);
            tableLayoutPanelMain_KVE.Controls.Add(numericUpDownId_KVE, 1, 0);
            tableLayoutPanelMain_KVE.Controls.Add(labelFullName_KVE, 0, 1);
            tableLayoutPanelMain_KVE.Controls.Add(textBoxFullName_KVE, 1, 1);
            tableLayoutPanelMain_KVE.Controls.Add(labelAddress_KVE, 0, 2);
            tableLayoutPanelMain_KVE.Controls.Add(textBoxAddress_KVE, 1, 2);
            tableLayoutPanelMain_KVE.Controls.Add(labelPhone_KVE, 0, 3);
            tableLayoutPanelMain_KVE.Controls.Add(textBoxPhone_KVE, 1, 3);
            tableLayoutPanelMain_KVE.Controls.Add(labelCapital_KVE, 0, 4);
            tableLayoutPanelMain_KVE.Controls.Add(numericUpDownCapital_KVE, 1, 4);
            tableLayoutPanelMain_KVE.Controls.Add(panelButtons_KVE, 0, 5);
            tableLayoutPanelMain_KVE.Dock = DockStyle.Fill;
            tableLayoutPanelMain_KVE.Name = "tableLayoutPanelMain_KVE";
            tableLayoutPanelMain_KVE.Padding = new Padding(20);
            tableLayoutPanelMain_KVE.RowCount = 6;
            for (int i = 0; i < 5; i++) tableLayoutPanelMain_KVE.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutPanelMain_KVE.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            labelId_KVE.Dock = DockStyle.Fill;
            labelId_KVE.Name = "labelId_KVE";
            labelId_KVE.Text = "Номер:";
            labelId_KVE.TextAlign = ContentAlignment.MiddleLeft;

            numericUpDownId_KVE.Dock = DockStyle.Fill;
            numericUpDownId_KVE.Maximum = 999999;
            numericUpDownId_KVE.Minimum = 1;
            numericUpDownId_KVE.Name = "numericUpDownId_KVE";
            toolTipOwner_KVE.SetToolTip(numericUpDownId_KVE, "Уникальный номер владельца");

            labelFullName_KVE.Dock = DockStyle.Fill;
            labelFullName_KVE.Name = "labelFullName_KVE";
            labelFullName_KVE.Text = "ФИО:";
            labelFullName_KVE.TextAlign = ContentAlignment.MiddleLeft;

            textBoxFullName_KVE.Dock = DockStyle.Fill;
            textBoxFullName_KVE.Name = "textBoxFullName_KVE";
            toolTipOwner_KVE.SetToolTip(textBoxFullName_KVE, "Фамилия, имя и отчество владельца");

            labelAddress_KVE.Dock = DockStyle.Fill;
            labelAddress_KVE.Name = "labelAddress_KVE";
            labelAddress_KVE.Text = "Адрес:";
            labelAddress_KVE.TextAlign = ContentAlignment.MiddleLeft;

            textBoxAddress_KVE.Dock = DockStyle.Fill;
            textBoxAddress_KVE.Name = "textBoxAddress_KVE";
            toolTipOwner_KVE.SetToolTip(textBoxAddress_KVE, "Адрес проживания или регистрации владельца");

            labelPhone_KVE.Dock = DockStyle.Fill;
            labelPhone_KVE.Name = "labelPhone_KVE";
            labelPhone_KVE.Text = "Телефон:";
            labelPhone_KVE.TextAlign = ContentAlignment.MiddleLeft;

            textBoxPhone_KVE.Dock = DockStyle.Fill;
            textBoxPhone_KVE.Name = "textBoxPhone_KVE";
            toolTipOwner_KVE.SetToolTip(textBoxPhone_KVE, "Контактный телефон владельца");

            labelCapital_KVE.Dock = DockStyle.Fill;
            labelCapital_KVE.Name = "labelCapital_KVE";
            labelCapital_KVE.Text = "Капитал (₽):";
            labelCapital_KVE.TextAlign = ContentAlignment.MiddleLeft;

            numericUpDownCapital_KVE.DecimalPlaces = 2;
            numericUpDownCapital_KVE.Dock = DockStyle.Fill;
            numericUpDownCapital_KVE.Maximum = 100000000000M;
            numericUpDownCapital_KVE.Name = "numericUpDownCapital_KVE";
            numericUpDownCapital_KVE.ThousandsSeparator = true;
            toolTipOwner_KVE.SetToolTip(numericUpDownCapital_KVE, "Размер капитала владельца в рублях");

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
            toolTipOwner_KVE.SetToolTip(buttonCancel_KVE, "Отменить изменения и закрыть окно");

            buttonSave_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonSave_KVE.FlatAppearance.BorderSize = 0;
            buttonSave_KVE.FlatStyle = FlatStyle.Flat;
            buttonSave_KVE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            buttonSave_KVE.ForeColor = Color.White;
            buttonSave_KVE.Name = "buttonSave_KVE";
            buttonSave_KVE.Size = new Size(110, 32);
            buttonSave_KVE.Text = "Сохранить";
            toolTipOwner_KVE.SetToolTip(buttonSave_KVE, "Сохранить данные владельца");
            buttonSave_KVE.UseVisualStyleBackColor = false;
            buttonSave_KVE.Click += buttonSave_KVE_Click;

            AcceptButton = buttonSave_KVE;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonCancel_KVE;
            ClientSize = new Size(440, 320);
            Controls.Add(tableLayoutPanelMain_KVE);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormOwnerEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Владелец";

            tableLayoutPanelMain_KVE.ResumeLayout(false);
            tableLayoutPanelMain_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownId_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapital_KVE).EndInit();
            panelButtons_KVE.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelMain_KVE;
        private Label labelId_KVE;
        private NumericUpDown numericUpDownId_KVE;
        private Label labelFullName_KVE;
        private TextBox textBoxFullName_KVE;
        private Label labelAddress_KVE;
        private TextBox textBoxAddress_KVE;
        private Label labelPhone_KVE;
        private TextBox textBoxPhone_KVE;
        private Label labelCapital_KVE;
        private NumericUpDown numericUpDownCapital_KVE;
        private FlowLayoutPanel panelButtons_KVE;
        private Button buttonCancel_KVE;
        private Button buttonSave_KVE;
        private ToolTip toolTipOwner_KVE;
    }
}
