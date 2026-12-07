namespace InstituteManagement.Web.Services;

public class AppUiState
{
    public bool IsArabic { get; private set; } = true;
    public bool IsDarkMode { get; private set; }
    public event Action? OnChange;

    public string Direction => IsArabic ? "rtl" : "ltr";
    public string LangCode => IsArabic ? "ar" : "en";

    public void ToggleLanguage()
    {
        IsArabic = !IsArabic;
        OnChange?.Invoke();
    }

    public void SetLanguage(bool arabic)
    {
        IsArabic = arabic;
        OnChange?.Invoke();
    }

    public void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
        OnChange?.Invoke();
    }

    public string T(string ar, string en) => IsArabic ? ar : en;
}
