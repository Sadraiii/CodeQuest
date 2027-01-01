import AppIntents
import Foundation

// Siri shortcuts. iOS only lists the ones that are part of the app itself, not of an extension, so these
// are compiled into a static library that CodeQuest.Mobile links. Their description for iOS
// (Metadata.appintents) comes from building the same files as an app, see project.yml.
// A changed or new phrase or title also goes in Resources/*.lproj.

/// Hands a route to the app, which is running by now: PhoneSystem.cs listens for this.
enum ShortcutRoute {
    static func open(_ route: String) {
        NotificationCenter.default.post(
            name: Notification.Name("CodeQuestShortcut"), object: nil, userInfo: ["route": route])
    }

    /// The next lesson as the app last wrote it for the widgets, or the front page.
    static var nextLesson: String {
        guard let bundle = Bundle.main.bundleIdentifier,
              let text = UserDefaults(suiteName: "group." + bundle)?.string(forKey: "snapshot"),
              let route = Snapshot.decode(Data(text.utf8))?.nextLesson?.route
        else { return "/" }
        return route
    }
}

struct StartReviewIntent: AppIntent {
    static var title: LocalizedStringResource = "Start review"
    static var description = IntentDescription("Opens the cards that are due for review.")
    static var openAppWhenRun = true

    @MainActor
    func perform() async throws -> some IntentResult {
        ShortcutRoute.open("/review")
        return .result()
    }
}

struct ContinueLessonIntent: AppIntent {
    static var title: LocalizedStringResource = "Continue lesson"
    static var description = IntentDescription("Opens the next lesson.")
    static var openAppWhenRun = true

    @MainActor
    func perform() async throws -> some IntentResult {
        ShortcutRoute.open(ShortcutRoute.nextLesson)
        return .result()
    }
}

struct Shortcuts: AppShortcutsProvider {
    static var appShortcuts: [AppShortcut] {
        AppShortcut(
            intent: StartReviewIntent(),
            phrases: ["Start review in \(.applicationName)", "Review my cards in \(.applicationName)"],
            shortTitle: "Start review",
            systemImageName: "rectangle.on.rectangle")
        AppShortcut(
            intent: ContinueLessonIntent(),
            phrases: ["Continue my lesson in \(.applicationName)", "Continue lesson in \(.applicationName)"],
            shortTitle: "Continue lesson",
            systemImageName: "book")
    }
}

/// For the app's self-test: runs a shortcut the way iOS would. Nothing else can from inside a simulator.
@objc(CQShortcutProbe)
public final class ShortcutProbe: NSObject {
    @objc public static func run(_ name: NSString) {
        Task { @MainActor in
            if name == "review" {
                _ = try? await StartReviewIntent().perform()
            } else {
                _ = try? await ContinueLessonIntent().perform()
            }
        }
    }
}
