# CodeQuest for iPhone

The web app's Razor components, styles, fonts and scripts in a .NET MAUI Blazor Hybrid shell. It works
offline: SQLite on the phone, Python through Pyodide and C# through `CodeQuest.Runner.Wasm`, both in the
web view. Installing through TestFlight without a Mac is described in [docs/iphone.md](../../docs/iphone.md).

This project is not in `CodeQuest.slnx`, because it only builds on a Mac.

## Build on a Mac

```bash
dotnet workload install maui-ios
tools/mobile/fetch-pyodide.sh
tools/runner-tests/csharp/publish.sh src/CodeQuest.Mobile/wwwroot/runner/csharp

# The widgets (Swift), before building the app: iphonesimulator, or iphoneos for a device
tools/mobile/build-widgets.sh iphonesimulator

# Simulator
dotnet build src/CodeQuest.Mobile -t:Run -r iossimulator-arm64

# Signed .ipa
dotnet publish src/CodeQuest.Mobile -c Release -r ios-arm64 -p:ArchiveOnBuild=true \
  -p:CodesignKey="Apple Distribution: …" -p:CodesignProvision="<profile name>"
```

Override the bundle identifier with `-p:ApplicationId=…`.

## Self-test

With `CODEQUEST_SELFTEST=1` the app reads the database, runs a hello world and an endless loop in both
languages, and writes `SELFTEST …` lines to the console and to `Library/selftest.log` in its data folder,
ending in `SELFTEST DONE ok` or `SELFTEST DONE fail`.

```bash
SIMCTL_CHILD_CODEQUEST_SELFTEST=1 xcrun simctl launch --console booted com.sadraiii.codequest
```

## What differs from the web app

| | |
|---|---|
| Components | Compiled straight from `CodeQuest.Web` (see `LinkedWeb.props`), so design changes need nothing here. |
| Page shell | `wwwroot/index.html` stands in for `App.razor`: add new scripts and styles in both. Scoped `.razor.css` files aren't picked up; put styles in `app.css`. |
| Phone layout | `wwwroot/mobile/mobile.css`: safe areas, 44pt targets, no zoom on inputs. |
| Running code | `Services/JsCodeRunner.cs` instead of `CodeQuest.Sandbox`, with the same limits. |
| Language | Saved in Preferences; `/language/{code}` is a page instead of an endpoint. |
| Printing a certificate | The system print sheet. |
| Reminders | Local notifications, off until turned on in Settings, planned a week ahead by `CodeQuest.Core/Phone/ReminderPlanner.cs`. |
| Widgets | The app writes a snapshot (`WidgetSnapshot.cs`) to the App Group `group.<bundle id>` whenever progress or language changes. |
| Links | `codequest://open?route=/review` opens that page. |
