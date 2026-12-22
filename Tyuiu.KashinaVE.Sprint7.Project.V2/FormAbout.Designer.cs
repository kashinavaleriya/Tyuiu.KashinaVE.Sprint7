namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormAbout
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelHeader_KVE = new Panel();
            labelTitle_KVE = new Label();
            labelSubtitle_KVE = new Label();
            labelInfo_KVE = new Label();
            buttonClose_KVE = new Button();
            toolTipAbout_KVE = new ToolTip(components);
            panelHeader_KVE.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader_KVE
            // 
            panelHeader_KVE.BackColor = Color.FromArgb(0, 103, 192);
            panelHeader_KVE.Controls.Add(labelSubtitle_KVE);
            panelHeader_KVE.Controls.Add(labelTitle_KVE);
            panelHeader_KVE.Dock = DockStyle.Top;
            panelHeader_KVE.Location = new Point(0, 0);
            panelHeader_KVE.Name = "panelHeader_KVE";
            panelHeader_KVE.Size = new Size(480, 76);
            panelHeader_KVE.TabIndex = 0;
            // 
            // labelTitle_KVE
            // 
            labelTitle_KVE.AutoSize = true;
            labelTitle_KVE.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelTitle_KVE.ForeColor = Color.White;
            labelTitle_KVE.Location = new Point(20, 14);
            labelTitle_KVE.Name = "labelTitle_KVE";
            labelTitle_KVE.Size = new Size(277, 25);
            labelTitle_KVE.TabIndex = 0;
            labelTitle_KVE.Text = "ИС «Торговая сеть» (Вариант 2)";
            // 
            // labelSubtitle_KVE
            // 
            labelSubtitle_KVE.AutoSize = true;
            labelSubtitle_KVE.Font = new Font("Segoe UI", 9F);
            labelSubtitle_KVE.ForeColor = Color.FromArgb(220, 235, 250);
            labelSubtitle_KVE.Location = new Point(20, 44);
            labelSubtitle_KVE.Name = "labelSubtitle_KVE";
            labelSubtitle_KVE.Size = new Size(343, 15);
            labelSubtitle_KVE.TabIndex = 1;
            labelSubtitle_KVE.Text = "Автоматизированное рабочее место управления сетью магазинов";
            // 
            // labelInfo_KVE
            // 
            labelInfo_KVE.Font = new Font("Segoe UI", 10F);
            labelInfo_KVE.ForeColor = Color.FromArgb(32, 32, 32);
            labelInfo_KVE.Location = new Point(24, 96);
            labelInfo_KVE.Name = "labelInfo_KVE";
            labelInfo_KVE.Size = new Size(432, 145);
            labelInfo_KVE.TabIndex = 1;
            labelInfo_KVE.Text = "Разработчик: Кашина Валерия Евгеньевна\r\nГруппа: ИБКСб-26-1\r\nУчебное заведение: Тюменский индустриальный университет (ТИУ)\r\n\r\nДисциплина: Программирование на C# (Спринт 7)\r\nПлатформа: .NET 8.0 / Windows Forms\r\nХранение данных: локальные CSV-файлы (UTF-8)";
            // 
            // buttonClose_KVE
            // 
            buttonClose_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonClose_KVE.DialogResult = DialogResult.OK;
            buttonClose_KVE.FlatAppearance.BorderSize = 0;
            buttonClose_KVE.FlatStyle = FlatStyle.Flat;
            buttonClose_KVE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            buttonClose_KVE.ForeColor = Color.White;
            buttonClose_KVE.Location = new Point(346, 256);
            buttonClose_KVE.Name = "buttonClose_KVE";
            buttonClose_KVE.Size = new Size(110, 34);
            buttonClose_KVE.TabIndex = 2;
            buttonClose_KVE.Text = "Закрыть";
            toolTipAbout_KVE.SetToolTip(buttonClose_KVE, "Закрыть окно сведений о разработчике");
            buttonClose_KVE.UseVisualStyleBackColor = false;
            buttonClose_KVE.Click += buttonClose_KVE_Click;
            // 
            // FormAbout
            // 
            AcceptButton = buttonClose_KVE;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonClose_KVE;
            ClientSize = new Size(480, 310);
            Controls.Add(buttonClose_KVE);
            Controls.Add(labelInfo_KVE);
            Controls.Add(panelHeader_KVE);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе — Торговая сеть";
            panelHeader_KVE.ResumeLayout(false);
            panelHeader_KVE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader_KVE;
        private Label labelTitle_KVE;
        private Label labelSubtitle_KVE;
        private Label labelInfo_KVE;
        private Button buttonClose_KVE;
        private ToolTip toolTipAbout_KVE;
    }
}
