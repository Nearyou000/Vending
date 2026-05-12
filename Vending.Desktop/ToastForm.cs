using System.Timers;

namespace Vending.Desktop;

public enum ToastType
{
    Critical,
    Warning,
    Info
}

public partial class ToastForm : Form
{
    private System.Windows.Forms.Timer _timer;
    private int _durationMs;

    public ToastForm(ToastType type, string message, int durationSeconds = 5)
    {
        InitializeComponent();
        _durationMs = durationSeconds * 1000;

        this.FormBorderStyle = FormBorderStyle.None;
        this.ShowInTaskbar = false;
        this.TopMost = true;
        this.StartPosition = FormStartPosition.Manual;
        this.Size = new Size(350, 80);

        Color backColor;
        string icon;

        switch (type)
        {
            case ToastType.Critical:
                backColor = Color.FromArgb(220, 53, 69);
                icon = "❌";
                break;
            case ToastType.Warning:
                backColor = Color.FromArgb(255, 193, 7);
                icon = "⚠️";
                break;
            default:
                backColor = Color.FromArgb(40, 167, 69);
                icon = "ℹ️";
                break;
        }

        this.BackColor = backColor;

        var lblIcon = new Label
        {
            Text = icon,
            Font = new Font("Arial", 18),
            Location = new Point(10, 12),
            Size = new Size(30, 30),
            ForeColor = Color.White
        };

        var lblMessage = new Label
        {
            Text = message,
            Font = new Font("Arial", 9),
            Location = new Point(45, 8),
            Size = new Size(265, 45),
            ForeColor = Color.White
        };

        var btnClose = new Button
        {
            Text = "×",
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 12, FontStyle.Bold),
            Location = new Point(315, 5),
            Size = new Size(30, 30),
            ForeColor = Color.White,
            BackColor = Color.Transparent
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => this.Close();

        Controls.Add(lblIcon);
        Controls.Add(lblMessage);
        Controls.Add(btnClose);

        // Автозакрытие
        _timer = new System.Windows.Forms.Timer();
        _timer.Interval = _durationMs;
        _timer.Tick += (s, e) => { _timer.Stop(); this.Close(); };
        _timer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        ControlPaint.DrawBorder(e.Graphics, ClientRectangle, Color.White, ButtonBorderStyle.Solid);
    }
}