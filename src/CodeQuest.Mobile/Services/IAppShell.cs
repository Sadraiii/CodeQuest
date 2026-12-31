using CodeQuest.Core.Phone;

namespace CodeQuest.Mobile.Services;

/// <summary>What the components need from the phone around the web view.</summary>
public interface IAppShell
{
    /// <summary>The language the learner chose, or <see langword="null"/> to follow the phone.</summary>
    string? SavedLanguage { get; set; }

    /// <summary>"auto", "light" or "dark", as js/theme.js keeps it. Setting it also colours the status bar.</summary>
    string Theme { get; set; }

    /// <summary>Which reminders are on, and when. Off until turned on.</summary>
    ReminderChoices Reminders { get; set; }

    /// <summary>Opens the system print sheet for the page, which can also save it as a PDF.</summary>
    void PrintPage();
}
