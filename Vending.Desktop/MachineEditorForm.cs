using Newtonsoft.Json;
using Vending.Desktop.Models;
using Vending.Desktop.Services;

namespace Vending.Desktop;

public partial class MachineEditorForm : Form
{
    private VendingMachineDto? _machine;
    private ApiService _api = new();
    private TextBox txtAddress, txtModel, txtManufacturer, txtSerial, txtInventory, txtCountry;
    private ComboBox cmbStatus, cmbPayment;
    private NumericUpDown numRevenue, numResource, numMaintTime, numVerifInterval;
    private DateTimePicker dtpManufacture, dtpCommissioning, dtpLastVerif, dtpNextMaint;
    private Button btnSave, btnCancel;
    private Label lblTitle;

    public MachineEditorForm(VendingMachineDto? machine = null)
    {
        _machine = machine;
        InitializeComponent();
        this.Text = machine == null ? "Создание торгового автомата" : "Редактирование торгового автомата";
        this.Size = new Size(500, 680);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        SetupUI();
        if (machine != null) FillFields(machine);
    }

    private void SetupUI()
    {
        int y = 20;
        int xLabel = 20, xField = 180;
        int wLabel = 150, wField = 250;

        lblTitle = new Label
        {
            Text = _machine == null ? "Создание ТА" : "Редактирование ТА",
            Font = new Font("Arial", 14, FontStyle.Bold),
            Location = new Point(xLabel, y),
            Size = new Size(400, 30)
        };
        Controls.Add(lblTitle);

        // Адрес
        var lbl = new Label { Text = "Адрес:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) };
        txtAddress = new TextBox { Location = new Point(xField, y), Size = new Size(wField, 25) };

        // Модель
        y += 35;
        AddField("Модель:", y, out txtModel);

        // Производитель
        y += 35;
        AddField("Производитель:", y, out txtManufacturer);

        // Тип оплаты
        y += 35;
        cmbPayment = new ComboBox
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbPayment.Items.AddRange(new[] { "Card", "Cash", "Both" });
        cmbPayment.SelectedIndex = 0;
        Controls.Add(new Label { Text = "Тип оплаты:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(cmbPayment);

        // Серийный номер
        y += 35;
        AddField("Серийный номер:", y, out txtSerial);

        // Инвентарный номер
        y += 35;
        AddField("Инвентарный номер:", y, out txtInventory);

        // Статус
        y += 35;
        cmbStatus = new ComboBox
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbStatus.Items.AddRange(new[] { "Working", "OutOfOrder", "UnderMaintenance" });
        cmbStatus.SelectedIndex = 0;
        Controls.Add(new Label { Text = "Статус:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(cmbStatus);

        // Страна
        y += 35;
        AddField("Страна:", y, out txtCountry);

        // Доход
        y += 35;
        numRevenue = new NumericUpDown
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Maximum = 999_000_000,
            DecimalPlaces = 2
        };
        Controls.Add(new Label { Text = "Совокупный доход:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(numRevenue);

        // Ресурс
        y += 35;
        numResource = new NumericUpDown
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Maximum = 100_000,
            Minimum = 1,
            Value = 1000
        };
        Controls.Add(new Label { Text = "Ресурс (часы):", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(numResource);

        // Время обслуживания
        y += 35;
        numMaintTime = new NumericUpDown
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Maximum = 20,
            Minimum = 1,
            Value = 4
        };
        Controls.Add(new Label { Text = "Время обслуживания (ч):", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(numMaintTime);

        // Межповерочный интервал
        y += 35;
        numVerifInterval = new NumericUpDown
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Maximum = 120,
            Minimum = 1,
            Value = 12
        };
        Controls.Add(new Label { Text = "Межповерочный (мес):", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(numVerifInterval);

        // Даты
        y += 35;
        dtpManufacture = new DateTimePicker
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Format = DateTimePickerFormat.Short
        };
        Controls.Add(new Label { Text = "Дата изготовления:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(dtpManufacture);

        y += 35;
        dtpCommissioning = new DateTimePicker
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Format = DateTimePickerFormat.Short
        };
        Controls.Add(new Label { Text = "Дата ввода в экспл.:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(dtpCommissioning);

        y += 35;
        dtpLastVerif = new DateTimePicker
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Format = DateTimePickerFormat.Short
        };
        Controls.Add(new Label { Text = "Дата посл. поверки:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(dtpLastVerif);

        y += 35;
        dtpNextMaint = new DateTimePicker
        {
            Location = new Point(xField, y),
            Size = new Size(wField, 25),
            Format = DateTimePickerFormat.Short
        };
        Controls.Add(new Label { Text = "Дата след. ремонта:", Location = new Point(xLabel, y), Size = new Size(wLabel, 25) });
        Controls.Add(dtpNextMaint);

        // Кнопки
        y += 50;
        btnSave = new Button
        {
            Text = "Сохранить",
            Location = new Point(xField, y),
            Size = new Size(110, 35),
            BackColor = Color.FromArgb(40, 167, 69),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += BtnSave_Click;

        btnCancel = new Button
        {
            Text = "Отмена",
            Location = new Point(xField + 130, y),
            Size = new Size(110, 35),
            FlatStyle = FlatStyle.Flat
        };
        btnCancel.Click += (s, e) => this.Close();

        Controls.Add(btnSave);
        Controls.Add(btnCancel);
    }

    private void AddField(string label, int y, out TextBox textBox)
    {
        textBox = new TextBox { Location = new Point(180, y), Size = new Size(250, 25) };
        Controls.Add(new Label { Text = label, Location = new Point(20, y), Size = new Size(150, 25) });
        Controls.Add(textBox);
    }

    private void FillFields(VendingMachineDto m)
    {
        txtAddress.Text = m.Address ?? "";
        txtModel.Text = m.Model ?? "";
        txtManufacturer.Text = m.Manufacturer ?? "";
        txtSerial.Text = m.SerialNumber ?? "";
        txtInventory.Text = m.InventoryNumber ?? "";
        txtCountry.Text = m.Country ?? "";
        cmbPayment.SelectedItem = m.PaymentType ?? "Card";
        cmbStatus.SelectedItem = m.Status ?? "Working";
        numRevenue.Value = m.TotalRevenue;
        numResource.Value = m.ResourceHours > 0 ? m.ResourceHours : 1000;
        numMaintTime.Value = m.MaintenanceTimeHours > 0 ? m.MaintenanceTimeHours : 4;
        numVerifInterval.Value = m.VerificationIntervalMonths > 0 ? m.VerificationIntervalMonths : 12;
        dtpManufacture.Value = m.ManufactureDate > DateTime.MinValue ? m.ManufactureDate : DateTime.Today;
        dtpCommissioning.Value = m.CommissioningDate > DateTime.MinValue ? m.CommissioningDate : DateTime.Today;
        dtpLastVerif.Value = m.LastVerificationDate > DateTime.MinValue ? m.LastVerificationDate : DateTime.Today;
        dtpNextMaint.Value = m.NextMaintenanceDate > DateTime.MinValue ? m.NextMaintenanceDate : DateTime.Today.AddMonths(6);
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        var data = new
        {
            address = txtAddress.Text,
            model = txtModel.Text,
            manufacturer = txtManufacturer.Text,
            paymentType = cmbPayment.SelectedItem?.ToString() ?? "Card",
            totalRevenue = numRevenue.Value,
            serialNumber = txtSerial.Text,
            inventoryNumber = txtInventory.Text,
            manufactureDate = dtpManufacture.Value,
            commissioningDate = dtpCommissioning.Value,
            lastVerificationDate = dtpLastVerif.Value,
            verificationIntervalMonths = (int)numVerifInterval.Value,
            resourceHours = (int)numResource.Value,
            nextMaintenanceDate = dtpNextMaint.Value,
            maintenanceTimeHours = (int)numMaintTime.Value,
            status = cmbStatus.SelectedItem?.ToString() ?? "Working",
            country = txtCountry.Text
        };

        try
        {
            if (_machine == null)
            {
                var result = await _api.PostAsync("VendingMachines", data);
                var response = JsonConvert.DeserializeObject<dynamic>(result);
                if (response?.message != null)
                {
                    MessageBox.Show(Convert.ToString(response.message), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("ТА создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                await _api.PutAsync($"VendingMachines/{_machine.Id}", data);
                MessageBox.Show("ТА обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void MachineEditorForm_Load(object? sender, EventArgs e)
    {
        // пустой, всё уже сделано в конструкторе
    }
}