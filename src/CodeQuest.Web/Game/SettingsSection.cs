namespace CodeQuest.Web.Game;

/// <summary>An extra section on the Settings page, registered by the host. The web app has none; the iPhone app does.</summary>
public sealed record SettingsSection(Type Component);
