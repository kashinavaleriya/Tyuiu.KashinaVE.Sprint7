namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormGuide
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
            labelHeader_KVE = new Label();
            panelBottom_KVE = new Panel();
            buttonClose_KVE = new Button();
            richTextBoxGuide_KVE = new RichTextBox();
            toolTipGuide_KVE = new ToolTip(components);
            panelBottom_KVE.SuspendLayout();
            SuspendLayout();
            // 
            // labelHeader_KVE
            // 
            labelHeader_KVE.BackColor = Color.FromArgb(243, 244, 246);
            labelHeader_KVE.Dock = DockStyle.Top;
            labelHeader_KVE.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelHeader_KVE.ForeColor = Color.FromArgb(24, 24, 27);
            labelHeader_KVE.Location = new Point(0, 0);
            labelHeader_KVE.Name = "labelHeader_KVE";
            labelHeader_KVE.Size = new Size(640, 52);
            labelHeader_KVE.TabIndex = 0;
            labelHeader_KVE.Text = "   Краткое руководство пользователя";
            labelHeader_KVE.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelBottom_KVE
            // 
            panelBottom_KVE.BackColor = Color.FromArgb(243, 244, 246);
            panelBottom_KVE.Controls.Add(buttonClose_KVE);
            panelBottom_KVE.Dock = DockStyle.Bottom;
            panelBottom_KVE.Location = new Point(0, 426);
            panelBottom_KVE.Name = "panelBottom_KVE";
            panelBottom_KVE.Padding = new Padding(12, 10, 16, 10);
            panelBottom_KVE.Size = new Size(640, 54);
            panelBottom_KVE.TabIndex = 1;
            // 
            // buttonClose_KVE
            // 
            buttonClose_KVE.BackColor = Color.FromArgb(0, 103, 192);
            buttonClose_KVE.Cursor = Cursors.Hand;
            buttonClose_KVE.DialogResult = DialogResult.OK;
            buttonClose_KVE.Dock = DockStyle.Right;
            buttonClose_KVE.FlatAppearance.BorderSize = 0;
            buttonClose_KVE.FlatStyle = FlatStyle.Flat;
            buttonClose_KVE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            buttonClose_KVE.ForeColor = Color.White;
            buttonClose_KVE.Location = new Point(514, 10);
            buttonClose_KVE.Name = "buttonClose_KVE";
            buttonClose_KVE.Size = new Size(110, 34);
            buttonClose_KVE.TabIndex = 0;
            buttonClose_KVE.Text = "Понятно";
            toolTipGuide_KVE.SetToolTip(buttonClose_KVE, "Закрыть руководство пользователя");
            buttonClose_KVE.UseVisualStyleBackColor = false;
            buttonClose_KVE.Click += buttonClose_KVE_Click;
            // 
            // richTextBoxGuide_KVE
            // 
            richTextBoxGuide_KVE.BackColor = Color.White;
            richTextBoxGuide_KVE.BorderStyle = BorderStyle.None;
            richTextBoxGuide_KVE.Dock = DockStyle.Fill;
            richTextBoxGuide_KVE.Font = new Font("Segoe UI", 10F);
            richTextBoxGuide_KVE.ForeColor = Color.FromArgb(32, 32, 32);
            richTextBoxGuide_KVE.Location = new Point(0, 52);
            richTextBoxGuide_KVE.Name = "richTextBoxGuide_KVE";
            richTextBoxGuide_KVE.ReadOnly = true;
            richTextBoxGuide_KVE.Size = new Size(640, 374);
            richTextBoxGuide_KVE.TabIndex = 2;
            richTextBoxGuide_KVE.Text = "1. НАВИГАЦИЯ ПО РАЗДЕЛАМ\nДля переключения между таблицами используйте боковую панель слева:\n• Главная — сводные показатели сети и важные уведомления по остаткам.\n• Магазины, Владельцы, Поставщики, Товары — справочники торговой сети.\n• Склад — текущие остатки товаров по магазинам и контроль минимумов.\n• Поставки и Продажи — оформление прихода товаров и розничных продаж.\n• Статистика и графики — аналитические показатели (сумма, среднее, min, max) и визуальные диаграммы.\n\n2. ДОБАВЛЕНИЕ, ИЗМЕНЕНИЕ И УДАЛЕНИЕ ЗАПИСЕЙ\n• Нажмите «Добавить» на верхней панели инструментов раздела, заполните поля в открывшемся окне и нажмите «Сохранить».\n• Для редактирования выделите нужную строку в таблице (или сделайте двойной клик по ней) и нажмите «Изменить».\n• Для удаления выделите строку и нажмите «Удалить» (удаление невозможно, если на запись ссылаются другие таблицы).\n\n3. ПОИСК, СОРТИРОВКА И ФИЛЬТРАЦИЯ\n• Введите текст в строку поиска над таблицей — фильтрация выполняется мгновенно.\n• Используйте выпадающие списки над таблицей для фильтрации по категориям/статусам и сортировки данных.\n\n4. ХРАНЕНИЕ ДАННЫХ\nВсе изменения автоматически сохраняются в CSV-файлах в папке «Данные» рядом с программой.";
            toolTipGuide_KVE.SetToolTip(richTextBoxGuide_KVE, "Текст инструкции по работе с программой");
            // 
            // FormGuide
            // 
            AcceptButton = buttonClose_KVE;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonClose_KVE;
            ClientSize = new Size(640, 480);
            Controls.Add(richTextBoxGuide_KVE);
            Controls.Add(panelBottom_KVE);
            Controls.Add(labelHeader_KVE);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(560, 420);
            Name = "FormGuide";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя — Торговая сеть";
            panelBottom_KVE.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label labelHeader_KVE;
        private Panel panelBottom_KVE;
        private Button buttonClose_KVE;
        private RichTextBox richTextBoxGuide_KVE;
        private ToolTip toolTipGuide_KVE;
    }
}
