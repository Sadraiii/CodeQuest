import Foundation

/// What the app last wrote to the shared App Group. The keys are a contract with the C# side.
struct Snapshot: Decodable {
    struct Lesson: Decodable {
        let title: String
        let region: String
        let regionSlug: String
        let index: Int
        let total: Int
        let route: String
    }

    struct Quest: Decodable {
        let title: String
        var progress: Int
        let target: Int
    }

    let version: Int
    let language: String
    /// The local day, yyyy-MM-dd, that the numbers belong to.
    let day: String
    let hasHero: Bool
    var streak: Int
    /// The last local day on which practising still keeps the streak.
    let streakEnds: String?
    var practisedToday: Bool
    let cardsDue: Int
    let nextLesson: Lesson?
    var quests: [Quest]

    static func decode(_ data: Data) -> Snapshot? {
        guard let snapshot = try? JSONDecoder().decode(Snapshot.self, from: data), snapshot.version == 1 else {
            return nil
        }
        return snapshot
    }

    /// Reads the "snapshot" key of the App Group, stored as a string or as data.
    static func load() -> Snapshot? {
        guard let group = Bundle.main.object(forInfoDictionaryKey: "CQAppGroup") as? String,
              let defaults = UserDefaults(suiteName: group) else {
            return nil
        }
        if let text = defaults.string(forKey: "snapshot") {
            return decode(Data(text.utf8))
        }
        return defaults.data(forKey: "snapshot").flatMap(decode)
    }

    /// yyyy-MM-dd in the phone's time zone. These strings sort like the days they name.
    static func dayString(_ date: Date, timeZone: TimeZone = .current) -> String {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = timeZone
        let parts = calendar.dateComponents([.year, .month, .day], from: date)
        return String(format: "%04d-%02d-%02d", parts.year ?? 0, parts.month ?? 0, parts.day ?? 0)
    }

    /// The numbers as they stand on a given day, without the app having run since.
    func on(day other: String) -> Snapshot {
        var result = self
        if other > day {
            result.practisedToday = false
            result.quests = quests.map { quest in
                var reset = quest
                reset.progress = 0
                return reset
            }
        }
        if let streakEnds, other > streakEnds {
            result.streak = 0
        }
        return result
    }
}

/// What one timeline entry shows.
struct WidgetModel {
    let language: Language
    /// Nil until the app has written a snapshot for a hero.
    let data: Snapshot?

    init(snapshot: Snapshot?, date: Date) {
        language = Language(code: snapshot?.language ?? Locale.preferredLanguages.first ?? "en")
        if let snapshot, snapshot.hasHero {
            data = snapshot.on(day: Snapshot.dayString(date))
        } else {
            data = nil
        }
    }
}

/// Deep links the app opens.
enum DeepLink {
    static func open(_ route: String) -> URL {
        var parts = URLComponents()
        parts.scheme = "codequest"
        parts.host = "open"
        parts.queryItems = [URLQueryItem(name: "route", value: route)]
        return parts.url ?? URL(string: "codequest://open")!
    }
}
