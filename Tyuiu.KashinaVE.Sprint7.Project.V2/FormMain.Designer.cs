using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    partial class FormMain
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
            menuStripMain_KVE = new MenuStrip();
            toolStripMenuItemFile_KVE = new ToolStripMenuItem();
            toolStripMenuItemOpenFolder_KVE = new ToolStripMenuItem();
            toolStripMenuItemExportCsv_KVE = new ToolStripMenuItem();
            toolStripSeparatorFile_KVE = new ToolStripSeparator();
            toolStripMenuItemExit_KVE = new ToolStripMenuItem();
            toolStripMenuItemHelp_KVE = new ToolStripMenuItem();
            toolStripMenuItemGuide_KVE = new ToolStripMenuItem();
            toolStripMenuItemAbout_KVE = new ToolStripMenuItem();
            panelSidebar_KVE = new Panel();
            panelLogo_KVE = new Panel();
            labelAppTitle_KVE = new Label();
            labelAppSub_KVE = new Label();
            buttonNavDashboard_KVE = new Button();
            buttonNavStores_KVE = new Button();
            buttonNavOwners_KVE = new Button();
            buttonNavSuppliers_KVE = new Button();
            buttonNavProducts_KVE = new Button();
            buttonNavStock_KVE = new Button();
            buttonNavDeliveries_KVE = new Button();
            buttonNavSales_KVE = new Button();
            buttonNavStats_KVE = new Button();
            buttonNavAbout_KVE = new Button();
            panelWorkspace_KVE = new Panel();
            panelTopHeader_KVE = new Panel();
            labelSectionTitle_KVE = new Label();
            toolStripActions_KVE = new ToolStrip();
            toolStripButtonAdd_KVE = new ToolStripButton();
            toolStripButtonEdit_KVE = new ToolStripButton();
            toolStripButtonDelete_KVE = new ToolStripButton();
            toolStripButtonComplete_KVE = new ToolStripButton();
            toolStripButtonCancel_KVE = new ToolStripButton();
            toolStripButtonRefresh_KVE = new ToolStripButton();
            panelFilterBar_KVE = new Panel();
            labelSearch_KVE = new Label();
            textBoxSearch_KVE = new TextBox();
            labelFilter_KVE = new Label();
            comboBoxFilter_KVE = new ComboBox();
            labelSort_KVE = new Label();
            comboBoxSort_KVE = new ComboBox();
            dataGridViewMain_KVE = new DataGridView();
            panelDashboard_KVE = new Panel();
            panelStatsView_KVE = new Panel();
            statusStripMain_KVE = new StatusStrip();
            toolStripStatusLabelInfo_KVE = new ToolStripStatusLabel();
            toolTipMain_KVE = new ToolTip(components);

            menuStripMain_KVE.SuspendLayout();
            panelSidebar_KVE.SuspendLayout();
            panelLogo_KVE.SuspendLayout();
            panelWorkspace_KVE.SuspendLayout();
            panelTopHeader_KVE.SuspendLayout();
            toolStripActions_KVE.SuspendLayout();
            panelFilterBar_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain_KVE).BeginInit();
            statusStripMain_KVE.SuspendLayout();
            SuspendLayout();

            // 
            // menuStripMain_KVE
            // 
            menuStripMain_KVE.BackColor = Color.White;
            menuStripMain_KVE.Items.AddRange(new ToolStripItem[] { toolStripMenuItemFile_KVE, toolStripMenuItemHelp_KVE });
            menuStripMain_KVE.Location = new Point(0, 0);
            menuStripMain_KVE.Name = "menuStripMain_KVE";
            menuStripMain_KVE.Size = new Size(1220, 28);
            menuStripMain_KVE.TabIndex = 0;

            toolStripMenuItemFile_KVE.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemOpenFolder_KVE,
                toolStripMenuItemExportCsv_KVE,
                toolStripSeparatorFile_KVE,
                toolStripMenuItemExit_KVE
            });
            toolStripMenuItemFile_KVE.Name = "toolStripMenuItemFile_KVE";
            toolStripMenuItemFile_KVE.Text = "Файл";

            toolStripMenuItemOpenFolder_KVE.Name = "toolStripMenuItemOpenFolder_KVE";
            toolStripMenuItemOpenFolder_KVE.Text = "Открыть папку с CSV-данными";
            toolStripMenuItemOpenFolder_KVE.ToolTipText = "Открыть папку в Проводнике, где хранятся файлы CSV";
            toolStripMenuItemOpenFolder_KVE.Click += toolStripMenuItemOpenFolder_KVE_Click;

            toolStripMenuItemExportCsv_KVE.Name = "toolStripMenuItemExportCsv_KVE";
            toolStripMenuItemExportCsv_KVE.Text = "Экспортировать текущую таблицу в CSV...";
            toolStripMenuItemExportCsv_KVE.ToolTipText = "Сохранить отображаемую таблицу в отдельный CSV-файл";
            toolStripMenuItemExportCsv_KVE.Click += toolStripMenuItemExportCsv_KVE_Click;

            toolStripSeparatorFile_KVE.Name = "toolStripSeparatorFile_KVE";

            toolStripMenuItemExit_KVE.Name = "toolStripMenuItemExit_KVE";
            toolStripMenuItemExit_KVE.Text = "Выход";
            toolStripMenuItemExit_KVE.Click += (_, _) => Close();

            toolStripMenuItemHelp_KVE.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemGuide_KVE,
                toolStripMenuItemAbout_KVE
            });
            toolStripMenuItemHelp_KVE.Name = "toolStripMenuItemHelp_KVE";
            toolStripMenuItemHelp_KVE.Text = "Справка";

            toolStripMenuItemGuide_KVE.Name = "toolStripMenuItemGuide_KVE";
            toolStripMenuItemGuide_KVE.Text = "Руководство пользователя";
            toolStripMenuItemGuide_KVE.Click += toolStripMenuItemGuide_KVE_Click;

            toolStripMenuItemAbout_KVE.Name = "toolStripMenuItemAbout_KVE";
            toolStripMenuItemAbout_KVE.Text = "О программе и разработчике";
            toolStripMenuItemAbout_KVE.Click += toolStripMenuItemAbout_KVE_Click;

            // 
            // panelSidebar_KVE
            // 
            panelSidebar_KVE.BackColor = Color.FromArgb(243, 244, 246);
            panelSidebar_KVE.Controls.Add(buttonNavAbout_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavStats_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavSales_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavDeliveries_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavStock_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavProducts_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavSuppliers_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavOwners_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavStores_KVE);
            panelSidebar_KVE.Controls.Add(buttonNavDashboard_KVE);
            panelSidebar_KVE.Controls.Add(panelLogo_KVE);
            panelSidebar_KVE.Dock = DockStyle.Left;
            panelSidebar_KVE.Name = "panelSidebar_KVE";
            panelSidebar_KVE.Padding = new Padding(10, 0, 10, 12);
            panelSidebar_KVE.Size = new Size(235, 680);
            panelSidebar_KVE.TabIndex = 1;

            panelLogo_KVE.Controls.Add(labelAppSub_KVE);
            panelLogo_KVE.Controls.Add(labelAppTitle_KVE);
            panelLogo_KVE.Dock = DockStyle.Top;
            panelLogo_KVE.Name = "panelLogo_KVE";
            panelLogo_KVE.Size = new Size(215, 72);

            labelAppTitle_KVE.AutoSize = true;
            labelAppTitle_KVE.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelAppTitle_KVE.ForeColor = Color.FromArgb(0, 103, 192);
            labelAppTitle_KVE.Location = new Point(8, 14);
            labelAppTitle_KVE.Name = "labelAppTitle_KVE";
            labelAppTitle_KVE.Text = "Торговая сеть";

            labelAppSub_KVE.AutoSize = true;
            labelAppSub_KVE.Font = new Font("Segoe UI", 8.5F);
            labelAppSub_KVE.ForeColor = Color.FromArgb(100, 105, 115);
            labelAppSub_KVE.Location = new Point(10, 42);
            labelAppSub_KVE.Name = "labelAppSub_KVE";
            labelAppSub_KVE.Text = "Управление сетью магазинов";

            ConfigureNavButton(buttonNavDashboard_KVE, "buttonNavDashboard_KVE", "Главная (Сводка)", "Сводные показатели и уведомления по остаткам");
            ConfigureNavButton(buttonNavStores_KVE, "buttonNavStores_KVE", "Магазины", "Управление списком магазинов торговой сети");
            ConfigureNavButton(buttonNavOwners_KVE, "buttonNavOwners_KVE", "Владельцы", "Справочник владельцев магазинов и их капитала");
            ConfigureNavButton(buttonNavSuppliers_KVE, "buttonNavSuppliers_KVE", "Поставщики", "Контактные данные поставщиков товаров");
            ConfigureNavButton(buttonNavProducts_KVE, "buttonNavProducts_KVE", "Товары", "Каталог товаров, закупочные и розничные цены");
            ConfigureNavButton(buttonNavStock_KVE, "buttonNavStock_KVE", "Склад (Остатки)", "Остатки товаров по магазинам и минимальные пороги");
            ConfigureNavButton(buttonNavDeliveries_KVE, "buttonNavDeliveries_KVE", "Поставки", "Накладные поставок и приёмка товаров на склад");
            ConfigureNavButton(buttonNavSales_KVE, "buttonNavSales_KVE", "Продажи", "Розничные продажи и списание товаров по чекам");
            ConfigureNavButton(buttonNavStats_KVE, "buttonNavStats_KVE", "Статистика и графики", "Аналитика (сумма, среднее, min, max) и диаграммы");

            buttonNavAbout_KVE.Dock = DockStyle.Bottom;
            buttonNavAbout_KVE.FlatAppearance.BorderSize = 0;
            buttonNavAbout_KVE.FlatStyle = FlatStyle.Flat;
            buttonNavAbout_KVE.Font = new Font("Segoe UI", 9.5F);
            buttonNavAbout_KVE.ForeColor = Color.FromArgb(60, 65, 75);
            buttonNavAbout_KVE.Height = 38;
            buttonNavAbout_KVE.Name = "buttonNavAbout_KVE";
            buttonNavAbout_KVE.Padding = new Padding(12, 0, 0, 0);
            buttonNavAbout_KVE.Text = "О разработчике";
            buttonNavAbout_KVE.TextAlign = ContentAlignment.MiddleLeft;
            toolTipMain_KVE.SetToolTip(buttonNavAbout_KVE, "Сведения о разработчике и программе");
            buttonNavAbout_KVE.Click += toolStripMenuItemAbout_KVE_Click;

            // 
            // panelWorkspace_KVE
            // 
            panelWorkspace_KVE.BackColor = Color.FromArgb(249, 250, 251);
            panelWorkspace_KVE.Controls.Add(dataGridViewMain_KVE);
            panelWorkspace_KVE.Controls.Add(panelDashboard_KVE);
            panelWorkspace_KVE.Controls.Add(panelStatsView_KVE);
            panelWorkspace_KVE.Controls.Add(panelFilterBar_KVE);
            panelWorkspace_KVE.Controls.Add(toolStripActions_KVE);
            panelWorkspace_KVE.Controls.Add(panelTopHeader_KVE);
            panelWorkspace_KVE.Dock = DockStyle.Fill;
            panelWorkspace_KVE.Name = "panelWorkspace_KVE";
            panelWorkspace_KVE.Padding = new Padding(20, 12, 20, 12);

            panelTopHeader_KVE.Controls.Add(labelSectionTitle_KVE);
            panelTopHeader_KVE.Dock = DockStyle.Top;
            panelTopHeader_KVE.Height = 46;
            panelTopHeader_KVE.Name = "panelTopHeader_KVE";

            labelSectionTitle_KVE.AutoSize = true;
            labelSectionTitle_KVE.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            labelSectionTitle_KVE.ForeColor = Color.FromArgb(24, 24, 27);
            labelSectionTitle_KVE.Location = new Point(0, 6);
            labelSectionTitle_KVE.Name = "labelSectionTitle_KVE";
            labelSectionTitle_KVE.Text = "Главная";

            // 
            // toolStripActions_KVE
            // 
            toolStripActions_KVE.BackColor = Color.White;
            toolStripActions_KVE.GripStyle = ToolStripGripStyle.Hidden;
            toolStripActions_KVE.Items.AddRange(new ToolStripItem[]
            {
                toolStripButtonAdd_KVE,
                toolStripButtonEdit_KVE,
                toolStripButtonDelete_KVE,
                toolStripButtonComplete_KVE,
                toolStripButtonCancel_KVE,
                toolStripButtonRefresh_KVE
            });
            toolStripActions_KVE.Name = "toolStripActions_KVE";
            toolStripActions_KVE.Padding = new Padding(6, 4, 6, 4);

            toolStripButtonAdd_KVE.Name = "toolStripButtonAdd_KVE";
            toolStripButtonAdd_KVE.Text = "+ Добавить";
            toolStripButtonAdd_KVE.ToolTipText = "Создать новую запись в текущем разделе";
            toolStripButtonAdd_KVE.Click += toolStripButtonAdd_KVE_Click;

            toolStripButtonEdit_KVE.Name = "toolStripButtonEdit_KVE";
            toolStripButtonEdit_KVE.Text = "Изменить";
            toolStripButtonEdit_KVE.ToolTipText = "Редактировать выбранную запись";
            toolStripButtonEdit_KVE.Click += toolStripButtonEdit_KVE_Click;

            toolStripButtonDelete_KVE.Name = "toolStripButtonDelete_KVE";
            toolStripButtonDelete_KVE.Text = "Удалить";
            toolStripButtonDelete_KVE.ToolTipText = "Удалить выбранную запись";
            toolStripButtonDelete_KVE.Click += toolStripButtonDelete_KVE_Click;

            toolStripButtonComplete_KVE.Name = "toolStripButtonComplete_KVE";
            toolStripButtonComplete_KVE.Text = "✓ Выполнить поставку";
            toolStripButtonComplete_KVE.ToolTipText = "Провести поставку и зачислить товары на склад";
            toolStripButtonComplete_KVE.Visible = false;
            toolStripButtonComplete_KVE.Click += toolStripButtonComplete_KVE_Click;

            toolStripButtonCancel_KVE.Name = "toolStripButtonCancel_KVE";
            toolStripButtonCancel_KVE.Text = "✕ Отменить поставку";
            toolStripButtonCancel_KVE.ToolTipText = "Отменить ожидаемую поставку";
            toolStripButtonCancel_KVE.Visible = false;
            toolStripButtonCancel_KVE.Click += toolStripButtonCancel_KVE_Click;

            toolStripButtonRefresh_KVE.Name = "toolStripButtonRefresh_KVE";
            toolStripButtonRefresh_KVE.Text = "Обновить";
            toolStripButtonRefresh_KVE.ToolTipText = "Перечитать данные из CSV-файлов";
            toolStripButtonRefresh_KVE.Click += (_, _) => RefreshCurrentSection();

            // 
            // panelFilterBar_KVE
            // 
            panelFilterBar_KVE.BackColor = Color.White;
            panelFilterBar_KVE.Controls.Add(comboBoxSort_KVE);
            panelFilterBar_KVE.Controls.Add(labelSort_KVE);
            panelFilterBar_KVE.Controls.Add(comboBoxFilter_KVE);
            panelFilterBar_KVE.Controls.Add(labelFilter_KVE);
            panelFilterBar_KVE.Controls.Add(textBoxSearch_KVE);
            panelFilterBar_KVE.Controls.Add(labelSearch_KVE);
            panelFilterBar_KVE.Dock = DockStyle.Top;
            panelFilterBar_KVE.Height = 46;
            panelFilterBar_KVE.Name = "panelFilterBar_KVE";

            labelSearch_KVE.AutoSize = true;
            labelSearch_KVE.Location = new Point(10, 14);
            labelSearch_KVE.Name = "labelSearch_KVE";
            labelSearch_KVE.Text = "Поиск:";

            textBoxSearch_KVE.Location = new Point(62, 10);
            textBoxSearch_KVE.Name = "textBoxSearch_KVE";
            textBoxSearch_KVE.PlaceholderText = "Введите текст для поиска...";
            textBoxSearch_KVE.Size = new Size(240, 25);
            toolTipMain_KVE.SetToolTip(textBoxSearch_KVE, "Мгновенный поиск по полям текущей таблицы");
            textBoxSearch_KVE.TextChanged += (_, _) => ApplyFilterAndSort();

            labelFilter_KVE.AutoSize = true;
            labelFilter_KVE.Location = new Point(320, 14);
            labelFilter_KVE.Name = "labelFilter_KVE";
            labelFilter_KVE.Text = "Фильтр:";

            comboBoxFilter_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter_KVE.Location = new Point(380, 10);
            comboBoxFilter_KVE.Name = "comboBoxFilter_KVE";
            comboBoxFilter_KVE.Size = new Size(200, 25);
            toolTipMain_KVE.SetToolTip(comboBoxFilter_KVE, "Фильтрация записей по выбранному критерию");
            comboBoxFilter_KVE.SelectedIndexChanged += (_, _) => ApplyFilterAndSort();

            labelSort_KVE.AutoSize = true;
            labelSort_KVE.Location = new Point(598, 14);
            labelSort_KVE.Name = "labelSort_KVE";
            labelSort_KVE.Text = "Сортировка:";

            comboBoxSort_KVE.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort_KVE.Location = new Point(682, 10);
            comboBoxSort_KVE.Name = "comboBoxSort_KVE";
            comboBoxSort_KVE.Size = new Size(210, 25);
            toolTipMain_KVE.SetToolTip(comboBoxSort_KVE, "Выбор порядка сортировки строк в таблице");
            comboBoxSort_KVE.SelectedIndexChanged += (_, _) => ApplyFilterAndSort();

            // 
            // dataGridViewMain_KVE
            // 
            dataGridViewMain_KVE.AllowUserToAddRows = false;
            dataGridViewMain_KVE.AllowUserToDeleteRows = false;
            dataGridViewMain_KVE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMain_KVE.BackgroundColor = Color.White;
            dataGridViewMain_KVE.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewMain_KVE.ColumnHeadersHeight = 36;
            dataGridViewMain_KVE.Dock = DockStyle.Fill;
            dataGridViewMain_KVE.MultiSelect = false;
            dataGridViewMain_KVE.Name = "dataGridViewMain_KVE";
            dataGridViewMain_KVE.ReadOnly = true;
            dataGridViewMain_KVE.RowHeadersVisible = false;
            dataGridViewMain_KVE.RowTemplate.Height = 30;
            dataGridViewMain_KVE.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            toolTipMain_KVE.SetToolTip(dataGridViewMain_KVE, "Таблица данных (двойной клик — редактирование или просмотр состава)");
            dataGridViewMain_KVE.CellDoubleClick += dataGridViewMain_KVE_CellDoubleClick;

            // 
            // panelDashboard_KVE & panelStatsView_KVE
            // 
            panelDashboard_KVE.Dock = DockStyle.Fill;
            panelDashboard_KVE.Name = "panelDashboard_KVE";
            panelDashboard_KVE.Visible = false;

            panelStatsView_KVE.Dock = DockStyle.Fill;
            panelStatsView_KVE.Name = "panelStatsView_KVE";
            panelStatsView_KVE.Visible = false;

            // 
            // statusStripMain_KVE
            // 
            statusStripMain_KVE.BackColor = Color.White;
            statusStripMain_KVE.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelInfo_KVE });
            statusStripMain_KVE.Name = "statusStripMain_KVE";

            toolStripStatusLabelInfo_KVE.Name = "toolStripStatusLabelInfo_KVE";
            toolStripStatusLabelInfo_KVE.Text = "Готово к работе";

            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 730);
            Controls.Add(panelWorkspace_KVE);
            Controls.Add(panelSidebar_KVE);
            Controls.Add(menuStripMain_KVE);
            Controls.Add(statusStripMain_KVE);
            Font = new Font("Segoe UI", 9.5F);
            MainMenuStrip = menuStripMain_KVE;
            MinimumSize = new Size(980, 620);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ИС «Торговая сеть» — Вариант 2 | Кашина В. Е. (ИБКСб-26-1)";
            Load += FormMain_Load;

            menuStripMain_KVE.ResumeLayout(false);
            menuStripMain_KVE.PerformLayout();
            panelSidebar_KVE.ResumeLayout(false);
            panelLogo_KVE.ResumeLayout(false);
            panelLogo_KVE.PerformLayout();
            panelWorkspace_KVE.ResumeLayout(false);
            panelWorkspace_KVE.PerformLayout();
            panelTopHeader_KVE.ResumeLayout(false);
            panelTopHeader_KVE.PerformLayout();
            toolStripActions_KVE.ResumeLayout(false);
            toolStripActions_KVE.PerformLayout();
            panelFilterBar_KVE.ResumeLayout(false);
            panelFilterBar_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain_KVE).EndInit();
            statusStripMain_KVE.ResumeLayout(false);
            statusStripMain_KVE.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ConfigureNavButton(Button btn, string name, string text, string tooltip)
        {
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9.5F);
            btn.ForeColor = Color.FromArgb(40, 44, 52);
            btn.Height = 40;
            btn.Name = name;
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;
            toolTipMain_KVE.SetToolTip(btn, tooltip);
            btn.Click += NavigationButton_Click;
        }

        #endregion

        private MenuStrip menuStripMain_KVE;
        private ToolStripMenuItem toolStripMenuItemFile_KVE;
        private ToolStripMenuItem toolStripMenuItemOpenFolder_KVE;
        private ToolStripMenuItem toolStripMenuItemExportCsv_KVE;
        private ToolStripSeparator toolStripSeparatorFile_KVE;
        private ToolStripMenuItem toolStripMenuItemExit_KVE;
        private ToolStripMenuItem toolStripMenuItemHelp_KVE;
        private ToolStripMenuItem toolStripMenuItemGuide_KVE;
        private ToolStripMenuItem toolStripMenuItemAbout_KVE;
        private Panel panelSidebar_KVE;
        private Panel panelLogo_KVE;
        private Label labelAppTitle_KVE;
        private Label labelAppSub_KVE;
        private Button buttonNavDashboard_KVE;
        private Button buttonNavStores_KVE;
        private Button buttonNavOwners_KVE;
        private Button buttonNavSuppliers_KVE;
        private Button buttonNavProducts_KVE;
        private Button buttonNavStock_KVE;
        private Button buttonNavDeliveries_KVE;
        private Button buttonNavSales_KVE;
        private Button buttonNavStats_KVE;
        private Button buttonNavAbout_KVE;
        private Panel panelWorkspace_KVE;
        private Panel panelTopHeader_KVE;
        private Label labelSectionTitle_KVE;
        private ToolStrip toolStripActions_KVE;
        private ToolStripButton toolStripButtonAdd_KVE;
        private ToolStripButton toolStripButtonEdit_KVE;
        private ToolStripButton toolStripButtonDelete_KVE;
        private ToolStripButton toolStripButtonComplete_KVE;
        private ToolStripButton toolStripButtonCancel_KVE;
        private ToolStripButton toolStripButtonRefresh_KVE;
        private Panel panelFilterBar_KVE;
        private Label labelSearch_KVE;
        private TextBox textBoxSearch_KVE;
        private Label labelFilter_KVE;
        private ComboBox comboBoxFilter_KVE;
        private Label labelSort_KVE;
        private ComboBox comboBoxSort_KVE;
        private DataGridView dataGridViewMain_KVE;
        private Panel panelDashboard_KVE;
        private Panel panelStatsView_KVE;
        private StatusStrip statusStripMain_KVE;
        private ToolStripStatusLabel toolStripStatusLabelInfo_KVE;
        private ToolTip toolTipMain_KVE;
    }
}

