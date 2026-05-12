using Vending.Desktop.Services;

namespace Vending.Desktop;

public partial class LoginForm : Form
{
    private TextBox txtEmail = new();
    private TextBox txtPassword = new();
    private Button btnLogin = new();
    private Label lblError = new();

    public LoginForm()
    {
        InitializeComponent();
        SetupUI();
    }

    private void SetupUI()
    {
        this.Text = "Авторизация";
        this.Size = new Size(350, 250);
        this.StartPosition = FormStartPosition.CenterScreen;

        var lblEmail = new Label { Text = "Email:", Location = new Point(30, 30), Size = new Size(80, 25) };
        txtEmail.Location = new Point(120, 30);
        txtEmail.Size = new Size(180, 25);

        var lblPass = new Label { Text = "Пароль:", Location = new Point(30, 70), Size = new Size(80, 25) };
        txtPassword.Location = new Point(120, 70);
        txtPassword.Size = new Size(180, 25);
        txtPassword.PasswordChar = '*';

        btnLogin.Text = "Войти";
        btnLogin.Location = new Point(120, 110);
        btnLogin.Size = new Size(100, 35);
        btnLogin.Click += BtnLogin_Click;

        lblError.Location = new Point(30, 160);
        lblError.Size = new Size(270, 25);
        lblError.ForeColor = Color.Red;

        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblPass);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(lblError);
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        var api = new ApiService();

        var result = await api.PostAsync("Auth/login", new
        {
            email = txtEmail.Text.Trim(),
            password = txtPassword.Text
        });

        dynamic? response = Newtonsoft.Json.JsonConvert.DeserializeObject(result);

        if (response?.token != null)
        {
            ApiSettings.JwtToken = Convert.ToString(response.token);
            ApiSettings.FullName = Convert.ToString(response.fullName);
            ApiSettings.Role = Convert.ToString(response.role);

            var mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
        else
        {
            lblError.Text = "Неверный email или пароль";
        }
    }
}