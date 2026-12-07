namespace InstituteManagement.Web.Services;

public class ToastMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Kind { get; set; } = "success"; // success, danger, warning, info
}

public class ToastService
{
    public List<ToastMessage> Messages { get; } = new();
    public event Action? OnChange;

    public void ShowSuccess(string message, string title = "تم بنجاح") => Add(title, message, "success");
    public void ShowError(string message, string title = "تنبيه خطأ") => Add(title, message, "danger");
    public void ShowWarning(string message, string title = "تحذير") => Add(title, message, "warning");
    public void ShowInfo(string message, string title = "إشعار") => Add(title, message, "info");

    private void Add(string title, string message, string kind)
    {
        var msg = new ToastMessage { Title = title, Message = message, Kind = kind };
        Messages.Add(msg);
        OnChange?.Invoke();
        _ = Task.Run(async () =>
        {
            await Task.Delay(4500);
            Dismiss(msg.Id);
        });
    }

    public void Dismiss(Guid id)
    {
        var found = Messages.FirstOrDefault(m => m.Id == id);
        if (found is not null)
        {
            Messages.Remove(found);
            OnChange?.Invoke();
        }
    }
}
