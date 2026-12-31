using CodeQuest.Core.Phone;

namespace CodeQuest.Mobile.Services;

/// <summary>What iOS does for <see cref="PhoneSync"/>: notifications and widgets.</summary>
public interface IPhoneSystem
{
    /// <summary>Asks to send notifications; iOS only shows the question the first time.</summary>
    Task<bool> RequestPermissionAsync();

    /// <summary>The learner said no, so only iPhone Settings can change it.</summary>
    Task<bool> IsDeniedAsync();

    /// <summary>Replaces every notification still waiting.</summary>
    Task ScheduleAsync(IReadOnlyList<Reminder> reminders);

    /// <summary>Hands the widgets their data and redraws them.</summary>
    void PublishWidget(string json);

    /// <summary>Asks for a moment to finish while the app goes to the background.</summary>
    IDisposable KeepAwake();
}
