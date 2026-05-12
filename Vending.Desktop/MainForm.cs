using Vending.Desktop.Models;
using Vending.Desktop.Services;
using Newtonsoft.Json;
using Vending.Desktop.Services;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing.Drawing2D;

namespace Vending.Desktop;

public partial class MainForm : Form
{
    private System.Windows.Forms.DataVisualization.Charting.Chart? _salesChart;
    private Panel sidebarPanel;
    private Panel contentPanel;
    private Button btnMain;
    private Button btnMonitor;
    private Button btnAdmin;
    private Label lblUserInfo;
    private ApiService _api = new();
    private Panel topBarPanel;
    private Label lblProfileName;
    private Label lblProfileRole;
    private Panel profileDropdown;

    public MainForm()
    {
        InitializeComponent();
        this.Text = "ООО Торговые Автоматы";
        this.Size = new Size(1200, 750);
        this.StartPosition = FormStartPosition.Manual;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        SetupSidebar();
        SetupMainPage();

        ToastManager.Initialize(this);

        Task.Delay(2000).ContinueWith(_ =>
        {
            ToastManager.Show(ToastType.Info, "Успешно: система запущена. Добро пожаловать!");
        });

        Task.Delay(5000).ContinueWith(_ =>
        {
            ToastManager.Show(ToastType.Warning, "Внимание: заканчивается товар в ТА #3 (осталось 2 шт.)");
        });

        Task.Delay(8000).ContinueWith(_ =>
        {
            ToastManager.Show(ToastType.Critical, "Ошибка: нет сдачи в ТА #6!", 10);
        });
    }

    
    private Label CreateDropdownItem(string text, int y, Color? color = null)
    {
        var lbl = new Label
        {
            Text = text,
            Font = new Font("Arial", 9),
            ForeColor = color ?? Color.Black,
            Location = new Point(5, y),
            Size = new Size(185, 22)
        };
        lbl.MouseEnter += (s, e) => lbl.BackColor = Color.FromArgb(240, 240, 240);
        lbl.MouseLeave += (s, e) => lbl.BackColor = Color.White;
        return lbl;
    }

    private string GetInitials(string? fullName)
    {
        if (string.IsNullOrEmpty(fullName)) return "?";
        var parts = fullName.Split(' ');
        if (parts.Length >= 2)
            return $"{parts[0][0]}{parts[^1][0]}".ToUpper();
        return fullName[0].ToString().ToUpper();
    }

    private Button CreateSidebarButton(string text, int y)
    {
        return new Button
        {
            Text = text,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(33, 37, 41),
            Font = new Font("Arial", 10),
            Location = new Point(10, y),
            Size = new Size(200, 40),
            TextAlign = ContentAlignment.MiddleLeft,
            FlatAppearance = { BorderSize = 0 }
        };
    }

    private void SetupSidebar()
    {
        sidebarPanel = new Panel
        {
            Width = 220,
            BackColor = Color.FromArgb(33, 37, 41),
            Dock = DockStyle.Left
        };

        var logo = new Label
        {
            Text = "Лого",
            ForeColor = Color.White,
            Font = new Font("Arial", 14, FontStyle.Bold),
            Location = new Point(20, 20),
            Size = new Size(180, 30)
        };
        sidebarPanel.Controls.Add(logo);

        btnMain = CreateSidebarButton("Главная", 110);
        btnMonitor = CreateSidebarButton("Монитор ТА", 160);
        btnAdmin = CreateSidebarButton("Администрирование ТА", 210);

        btnMain.Click += (s, e) => SetupMainPage();
        btnMonitor.Click += (s, e) => SetupMonitorPage();
        btnAdmin.Click += (s, e) => SetupAdminPage();

        sidebarPanel.Controls.Add(btnMain);
        sidebarPanel.Controls.Add(btnMonitor);
        sidebarPanel.Controls.Add(btnAdmin);

        contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.WhiteSmoke
        };

        Controls.Add(contentPanel);
        Controls.Add(sidebarPanel);
    }

    private async void SetupMainPage()
    {
        contentPanel.Controls.Clear();

        // === ШАПКА ===
        var topBar = new Panel { Height = 55, BackColor = Color.White, Dock = DockStyle.Top };

        var lblSystem = new Label
        {
            Text = "ООО Торговые Автоматы",
            Font = new Font("Arial", 12, FontStyle.Bold),
            Location = new Point(20, 15),
            Size = new Size(300, 25)
        };

        // Кнопка профиля
        var btnProfile = new Button
        {
            Text = $"  ●  {ApiSettings.FullName}  ({ApiSettings.Role})  ▼",
            TextAlign = ContentAlignment.MiddleLeft,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 9),
            BackColor = Color.White,
            Size = new Size(300, 30),
            Location = new Point(600, 12),
            Anchor = AnchorStyles.Right | AnchorStyles.Top
        };
        btnProfile.FlatAppearance.BorderSize = 0;

        // Выпадающее меню
        var dropdown = new ContextMenuStrip();
        dropdown.Items.Add("👤 Мой профиль", null, (s, e) =>
            MessageBox.Show($"{ApiSettings.FullName}\nРоль: {ApiSettings.Role}", "Профиль"));
        dropdown.Items.Add("📋 Мои сессии", null, (s, e) =>
            MessageBox.Show("Текущая сессия активна", "Сессии"));
        dropdown.Items.Add("🚪 Выход", null, (s, e) =>
        {
            ApiSettings.JwtToken = null;
            new LoginForm().Show();
            this.Close();
        });

        btnProfile.Click += (s, e) => dropdown.Show(btnProfile, new Point(0, btnProfile.Height));

        topBar.Controls.Add(lblSystem);
        topBar.Controls.Add(btnProfile);
        contentPanel.Controls.Add(topBar);

        // === ОСНОВНОЙ КОНТЕНТ ===
        try
        {
            var machinesJson = await _api.GetStringAsync("VendingMachines?pageSize=100");
            var machines = JsonConvert.DeserializeObject<PagedResponse<VendingMachineDto>>(machinesJson ?? "{}");

            var newsJson = await _api.GetStringAsync("News");
            var news = JsonConvert.DeserializeObject<List<NewsDto>>(newsJson ?? "[]");

            int total = machines?.Items.Count ?? 0;
            int working = machines?.Items.Count(m => m.Status == "Working") ?? 0;
            int outOfOrder = machines?.Items.Count(m => m.Status == "OutOfOrder") ?? 0;
            int underMaintenance = machines?.Items.Count(m => m.Status == "UnderMaintenance") ?? 0;

            decimal avgPrice = 92.22m;
            decimal totalRevenue = machines?.Items.Sum(m => m.TotalRevenue) ?? 0;
            int percent = total > 0 ? (int)((double)working / total * 100) : 0;

            var effPanel = CreateInfoBlock("Эффективность сети",
                $"Работающие автоматы: {percent}%", 30, 125, 300, 100);

            var statePanel = CreateInfoBlock("Состояние сети",
                $"Работает: {working} | Не работает: {outOfOrder} | На обслуживании: {underMaintenance}",
                350, 125, 350, 100);

            var summaryPanel = CreateInfoBlock("Сводка",
                $"Средняя цена: {avgPrice:F2} руб.\nВыручка: {totalRevenue:N0} руб.",
                720, 125, 350, 100);

            var salesPanel = new Panel
            {
                Location = new Point(30, 245),
                Size = new Size(500, 250),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            var salesTitle = new Label
            {
                Text = "Динамика продаж за последние 10 дней",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Location = new Point(10, 8),
                Size = new Size(480, 22)
            };

            var btnBySum = new Button
            {
                Text = "По сумме",
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, 30),
                Size = new Size(100, 25)
            };

            var btnByQuantity = new Button
            {
                Text = "По количеству",
                FlatStyle = FlatStyle.Flat,
                Location = new Point(115, 30),
                Size = new Size(110, 25)
            };

            _salesChart = new System.Windows.Forms.DataVisualization.Charting.Chart
            {
                Location = new Point(5, 60),
                Size = new Size(485, 180)
            };

            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
            _salesChart.ChartAreas.Add(chartArea);

            var series = new System.Windows.Forms.DataVisualization.Charting.Series("Sales")
            {
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
                Color = Color.FromArgb(54, 162, 235)
            };
            _salesChart.Series.Add(series);

            LoadChartData("sum");

            btnBySum.Click += (s, e) => LoadChartData("sum");
            btnByQuantity.Click += (s, e) => LoadChartData("quantity");

            salesPanel.Controls.Add(salesTitle);
            salesPanel.Controls.Add(btnBySum);
            salesPanel.Controls.Add(btnByQuantity);
            salesPanel.Controls.Add(_salesChart);

            string newsText = "Нет новостей";
            if (news != null && news.Count > 0)
                newsText = string.Join("\n", news.Select(n => $"• {n.Title} ({n.PublishDate:dd.MM.yyyy})"));

            var newsPanel = CreateInfoBlock("Новости", newsText, 550, 245, 520, 250);

            contentPanel.Controls.Add(effPanel);
            contentPanel.Controls.Add(statePanel);
            contentPanel.Controls.Add(summaryPanel);
            contentPanel.Controls.Add(salesPanel);
            contentPanel.Controls.Add(newsPanel);
        }
        catch (Exception ex)
        {
            var errorLabel = new Label
            {
                Text = $"Ошибка загрузки данных: {ex.Message}",
                ForeColor = Color.Red,
                Location = new Point(30, 80),
                Size = new Size(800, 100)
            };
            contentPanel.Controls.Add(errorLabel);
        }
    }

    private Panel CreateInfoBlock(string title, string content, int x, int y, int w, int h)
    {
        var panel = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Arial", 11, FontStyle.Bold),
            Location = new Point(10, 8),
            Size = new Size(w - 20, 22)
        };

        var lblContent = new Label
        {
            Text = content,
            Font = new Font("Arial", 10),
            Location = new Point(10, 35),
            Size = new Size(w - 20, h - 45)
        };

        panel.Controls.Add(lblTitle);
        panel.Controls.Add(lblContent);
        return panel;
    }

    private async void OpenMachineEditor(VendingMachineDto? machine)
    {
        VendingMachineDto? fullMachine = null;

        if (machine != null && machine.Id > 0)
        {
            var json = await _api.GetStringAsync($"VendingMachines/{machine.Id}");
            fullMachine = JsonConvert.DeserializeObject<VendingMachineDto>(json ?? "{}");
        }

        var editor = new MachineEditorForm(fullMachine);
        if (editor.ShowDialog() == DialogResult.OK)
        {
            await LoadMachines();
        }
    }

    private DataGridView dgvMonitor;
    private Panel monitorPanel;
    private Panel filterPanel;
    private ComboBox cmbStatusFilter;
    private ComboBox cmbConnectionFilter;
    private Button btnApplyFilter;
    private Button btnClearFilter;
    private Label lblTotalMachines;
    private Label lblTotalMoney;
    private Random _rnd = new();

    private async void SetupMonitorPage()
    {
        contentPanel.Controls.Clear();
        monitorPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
        contentPanel.Controls.Add(monitorPanel);

        var title = new Label
        {
            Text = "Монитор торговых автоматов",
            Font = new Font("Arial", 16, FontStyle.Bold),
            Location = new Point(20, 15),
            Size = new Size(400, 30)
        };
        monitorPanel.Controls.Add(title);

        var lblUpdated = new Label
        {
            Text = $"Данные актуальны на: {DateTime.Now:HH:mm:ss} (UTC+3)",
            Font = new Font("Arial", 9),
            ForeColor = Color.Gray,
            Location = new Point(20, 45),
            Size = new Size(300, 20)
        };
        monitorPanel.Controls.Add(lblUpdated);

        filterPanel = new Panel
        {
            Location = new Point(20, 75),
            Size = new Size(860, 50),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };

        var lblStatus = new Label { Text = "Общее состояние:", Location = new Point(15, 15), Size = new Size(110, 25) };
        cmbStatusFilter = new ComboBox
        {
            Location = new Point(125, 12),
            Size = new Size(140, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbStatusFilter.Items.AddRange(new[] { "Все", "Работает", "Не работает", "На обслуживании" });
        cmbStatusFilter.SelectedIndex = 0;

        var lblConnection = new Label { Text = "Подключение:", Location = new Point(290, 15), Size = new Size(90, 25) };
        cmbConnectionFilter = new ComboBox
        {
            Location = new Point(380, 12),
            Size = new Size(120, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbConnectionFilter.Items.AddRange(new[] { "Все", "Моб.", "EXE ST" });
        cmbConnectionFilter.SelectedIndex = 0;

        btnApplyFilter = new Button
        {
            Text = "Применить",
            Location = new Point(520, 10),
            Size = new Size(100, 30),
            FlatStyle = FlatStyle.Flat
        };
        btnApplyFilter.Click += async (s, e) => await LoadMonitorData();

        btnClearFilter = new Button
        {
            Text = "Очистить",
            Location = new Point(630, 10),
            Size = new Size(100, 30),
            FlatStyle = FlatStyle.Flat
        };
        btnClearFilter.Click += (s, e) =>
        {
            cmbStatusFilter.SelectedIndex = 0;
            cmbConnectionFilter.SelectedIndex = 0;
        };

        filterPanel.Controls.Add(lblStatus);
        filterPanel.Controls.Add(cmbStatusFilter);
        filterPanel.Controls.Add(lblConnection);
        filterPanel.Controls.Add(cmbConnectionFilter);
        filterPanel.Controls.Add(btnApplyFilter);
        filterPanel.Controls.Add(btnClearFilter);
        monitorPanel.Controls.Add(filterPanel);

        dgvMonitor = new DataGridView
        {
            Location = new Point(20, 140),
            Size = new Size(860, 420),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false
        };
        dgvMonitor.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
        monitorPanel.Controls.Add(dgvMonitor);

        var summaryPanel = new Panel
        {
            Location = new Point(20, 570),
            Size = new Size(860, 35),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        lblTotalMachines = new Label
        {
            Text = "Итого автоматов: 0",
            Location = new Point(15, 8),
            Size = new Size(300, 20),
            Font = new Font("Arial", 10, FontStyle.Bold)
        };

        lblTotalMoney = new Label
        {
            Text = "Денег в автоматах: 0 р.",
            Location = new Point(400, 8),
            Size = new Size(400, 20),
            Font = new Font("Arial", 10, FontStyle.Bold)
        };

        summaryPanel.Controls.Add(lblTotalMachines);
        summaryPanel.Controls.Add(lblTotalMoney);
        monitorPanel.Controls.Add(summaryPanel);

        var btnExport = new Button
        {
            Text = "Экспорт в Excel",
            Location = new Point(750, 135),
            Size = new Size(130, 30),
            FlatStyle = FlatStyle.Flat
        };
        btnExport.Click += (s, e) => MessageBox.Show("Экспорт будет реализован позже", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
        monitorPanel.Controls.Add(btnExport);

        await LoadMonitorData();
    }

    private async Task LoadMonitorData()
    {
        try
        {
            var json = await _api.GetStringAsync("VendingMachines?pageSize=100");
            var data = JsonConvert.DeserializeObject<PagedResponse<VendingMachineDto>>(json ?? "{}");
            var allMachines = data?.Items ?? new List<VendingMachineDto>();

            var filtered = allMachines.AsEnumerable();

            string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "Все";
            if (statusFilter == "Работает") filtered = filtered.Where(m => m.Status == "Working");
            else if (statusFilter == "Не работает") filtered = filtered.Where(m => m.Status == "OutOfOrder");
            else if (statusFilter == "На обслуживании") filtered = filtered.Where(m => m.Status == "UnderMaintenance");

            var items = filtered.ToList();

            dgvMonitor.Columns.Clear();
            dgvMonitor.Columns.Add("Number", "№");
            dgvMonitor.Columns.Add("Machine", "Торговый автомат");
            dgvMonitor.Columns.Add("Connection", "Связь");
            dgvMonitor.Columns.Add("Load", "Загрузка");
            dgvMonitor.Columns.Add("Money", "Денежные средства");
            dgvMonitor.Columns.Add("Events", "События");
            dgvMonitor.Columns.Add("Equipment", "Оборудование");
            dgvMonitor.Columns.Add("Info", "Информация");
            dgvMonitor.Columns.Add("Extra", "Доп.");

            decimal totalMoney = 0;

            for (int i = 0; i < items.Count; i++)
            {
                var m = items[i];
                var cash = _rnd.Next(0, 2000);
                var coins = _rnd.Next(0, 300);
                var total = cash + coins * 5;
                totalMoney += total;

                var salePercent = _rnd.Next(10, 90);
                var loadPercent = _rnd.Next(10, 90);
                var equipStatus = _rnd.Next(0, 2) == 0 ? "Моб" : "EXE ST";
                var events = new[] { "11 мин. назад", "2 дня назад", "5 часов назад", "вчера" };
                var eventText = events[_rnd.Next(events.Length)];

                dgvMonitor.Rows.Add(
                    i + 1,
                    $"{m.Id} - {m.Model}\n{m.Address}",
                    equipStatus,
                    $"{loadPercent}%",
                    $"{cash} р. ({coins} монет)\n{total} р.",
                    eventText,
                    $"📶 {salePercent}%",
                    $"📦 {loadPercent}/{_rnd.Next(50, 100)}",
                    $"🟢 {loadPercent}/{_rnd.Next(10, 50)}"
                );

                if (m.Status == "OutOfOrder")
                {
                    dgvMonitor.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                }
                else if (m.Status == "UnderMaintenance")
                {
                    dgvMonitor.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 255);
                }
                else
                {
                    dgvMonitor.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                }
            }

            int totalCount = items.Count;
            int working = items.Count(m => m.Status == "Working");
            int outOfOrder = items.Count(m => m.Status == "OutOfOrder");
            int underMaintenance = items.Count(m => m.Status == "UnderMaintenance");

            lblTotalMachines.Text = $"Итого автоматов: {totalCount} ({working} / {outOfOrder} / {underMaintenance})";
            lblTotalMoney.Text = $"Денег в автоматах: {totalMoney} р.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки монитора: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private DataGridView dgvMachines;
    private Panel adminPanel;
    private TextBox txtSearch;
    private ComboBox cmbPageSize;
    private Label lblPageInfo;
    private Button btnPrevPage;
    private Button btnNextPage;
    private Button btnAddMachine;
    private int currentPage = 1;
    private int pageSize = 10;
    private int totalItems = 0;
    private string searchText = "";

    private async void SetupAdminPage()
    {
        contentPanel.Controls.Clear();
        adminPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
        contentPanel.Controls.Add(adminPanel);

        var title = new Label
        {
            Text = "Администрирование торговых автоматов",
            Font = new Font("Arial", 16, FontStyle.Bold),
            Location = new Point(20, 15),
            Size = new Size(500, 30)
        };
        adminPanel.Controls.Add(title);

        btnAddMachine = new Button
        {
            Text = "+ Добавить ТА",
            Location = new Point(750, 15),
            Size = new Size(150, 35),
            BackColor = Color.FromArgb(40, 167, 69),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAddMachine.FlatAppearance.BorderSize = 0;
        btnAddMachine.Click += (s, e) => OpenMachineEditor(null);
        adminPanel.Controls.Add(btnAddMachine);

        var lblSearch = new Label { Text = "Поиск:", Location = new Point(20, 55), Size = new Size(50, 25) };
        txtSearch = new TextBox { Location = new Point(75, 52), Size = new Size(200, 25) };
        var btnSearch = new Button
        {
            Text = "Найти",
            Location = new Point(280, 50),
            Size = new Size(75, 30),
            FlatStyle = FlatStyle.Flat
        };
        btnSearch.Click += async (s, e) => { currentPage = 1; searchText = txtSearch.Text; await LoadMachines(); };
        adminPanel.Controls.Add(lblSearch);
        adminPanel.Controls.Add(txtSearch);
        adminPanel.Controls.Add(btnSearch);

        dgvMachines = new DataGridView
        {
            Location = new Point(20, 90),
            Size = new Size(880, 480),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false
        };
        dgvMachines.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
        adminPanel.Controls.Add(dgvMachines);

        dgvMachines.CellClick += async (s, e) =>
        {
            if (e.RowIndex < 0 || dgvMachines.Rows.Count == 0) return;
            var machineId = Convert.ToInt32(dgvMachines.Rows[e.RowIndex].Cells["Id"].Value);

            if (e.ColumnIndex == dgvMachines.Columns["Edit"].Index)
            {
                OpenMachineEditor(new VendingMachineDto { Id = machineId });
            }
            else if (e.ColumnIndex == dgvMachines.Columns["Delete"].Index)
            {
                var result = MessageBox.Show("Удалить этот ТА?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    await _api.DeleteAsync($"VendingMachines/{machineId}");
                    await LoadMachines();
                }
            }
            else if (e.ColumnIndex == dgvMachines.Columns["Unbind"].Index)
            {
                var result = MessageBox.Show("Отвязать модем от ТА?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    await _api.PostAsync($"VendingMachines/{machineId}/unbind-modem", new { });
                    MessageBox.Show("Модем отвязан (ModemId = -1)", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadMachines();
                }
            }
        };

        var pagePanel = new Panel { Location = new Point(20, 580), Size = new Size(880, 40) };
        btnPrevPage = new Button { Text = "<", Location = new Point(0, 5), Size = new Size(40, 30), FlatStyle = FlatStyle.Flat };
        btnNextPage = new Button { Text = ">", Location = new Point(50, 5), Size = new Size(40, 30), FlatStyle = FlatStyle.Flat };
        lblPageInfo = new Label { Location = new Point(100, 10), Size = new Size(200, 25), Text = "Загрузка..." };
        cmbPageSize = new ComboBox
        {
            Location = new Point(700, 8),
            Size = new Size(80, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbPageSize.Items.AddRange(new object[] { 10, 20, 50 });
        cmbPageSize.SelectedItem = 10;
        cmbPageSize.SelectedIndexChanged += async (s, e) => { pageSize = (int)cmbPageSize.SelectedItem; currentPage = 1; await LoadMachines(); };
        var lblRows = new Label { Text = "Строк:", Location = new Point(650, 12), Size = new Size(50, 25) };

        btnPrevPage.Click += async (s, e) => { if (currentPage > 1) { currentPage--; await LoadMachines(); } };
        btnNextPage.Click += async (s, e) => { if (currentPage * pageSize < totalItems) { currentPage++; await LoadMachines(); } };

        pagePanel.Controls.Add(btnPrevPage);
        pagePanel.Controls.Add(btnNextPage);
        pagePanel.Controls.Add(lblPageInfo);
        pagePanel.Controls.Add(lblRows);
        pagePanel.Controls.Add(cmbPageSize);
        adminPanel.Controls.Add(pagePanel);

        await LoadMachines();
    }

    private async Task LoadMachines()
    {
        try
        {
            var json = await _api.GetStringAsync(
                $"VendingMachines?page={currentPage}&pageSize={pageSize}&search={Uri.EscapeDataString(searchText)}");
            var data = JsonConvert.DeserializeObject<PagedResponse<VendingMachineDto>>(json ?? "{}");

            totalItems = data?.Total ?? 0;
            dgvMachines.Columns.Clear();

            dgvMachines.Columns.Add("Id", "ID");
            dgvMachines.Columns.Add("Model", "Модель");
            dgvMachines.Columns.Add("CompanyName", "Компания");
            dgvMachines.Columns.Add("Address", "Адрес/Место");
            dgvMachines.Columns.Add("Status", "Статус");
            dgvMachines.Columns.Add("SerialNumber", "Серийный номер");

            var editCol = new DataGridViewButtonColumn
            {
                Name = "Edit",
                Text = "✏️",
                UseColumnTextForButtonValue = true,
                Width = 40
            };
            var deleteCol = new DataGridViewButtonColumn
            {
                Name = "Delete",
                Text = "🗑️",
                UseColumnTextForButtonValue = true,
                Width = 40
            };
            var unbindCol = new DataGridViewButtonColumn
            {
                Name = "Unbind",
                Text = "📡",
                UseColumnTextForButtonValue = true,
                Width = 40,
                ToolTipText = "Отвязать модем"
            };
            dgvMachines.Columns.Add(editCol);
            dgvMachines.Columns.Add(deleteCol);
            dgvMachines.Columns.Add(unbindCol);

            if (data?.Items != null)
            {
                foreach (var m in data.Items)
                {
                    dgvMachines.Rows.Add(
                        m.Id,
                        m.Model,
                        m.CompanyName ?? "-",
                        m.Address,
                        m.Status,
                        m.SerialNumber
                    );
                }
            }

            lblPageInfo.Text = $"Показано {data?.Items?.Count ?? 0} из {totalItems}";
            btnPrevPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage * pageSize < totalItems;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadChartData(string mode)
    {
        if (_salesChart == null) return;

        var rand = new Random();
        _salesChart.Series["Sales"].Points.Clear();

        for (int i = 9; i >= 0; i--)
        {
            var date = DateTime.Today.AddDays(-i);
            double value = mode == "sum"
                ? Math.Round(rand.NextDouble() * 5000 + 1000, 2)
                : rand.Next(5, 50);

            _salesChart.Series["Sales"].Points.AddXY(date.ToString("dd.MM"), value);
        }
    }
}