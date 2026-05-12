namespace Vending.Desktop.Services;

public static class ToastManager
{
    private static List<ToastForm> _activeToasts = new();
    private static Form? _parentForm;

    public static void Initialize(Form parent)
    {
        _parentForm = parent;
    }

    public static void Show(ToastType type, string message, int durationSeconds = 5)
    {
        if (_parentForm == null) return;

        _parentForm.Invoke(() =>
        {
            var toast = new ToastForm(type, message, durationSeconds);
            toast.FormClosed += (s, e) => _activeToasts.Remove(toast);

            // Позиционирование
            int offset = _activeToasts.Sum(t => t.Height + 10);
            int x = Screen.PrimaryScreen!.WorkingArea.Width - toast.Width - 20;
            int y = Screen.PrimaryScreen.WorkingArea.Height - toast.Height - 20 - offset;

            toast.Location = new Point(x, y);
            _activeToasts.Add(toast);
            toast.Show();
        });
    }
}