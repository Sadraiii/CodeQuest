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

    struct Region: Decodable {
        let slug: String
        let name: String
        let done: Int
        let total: Int
    }

    struct Week: Decodable {
        /// The week's Monday, yyyy-MM-dd.
        var start: String
        /// XP on each day, Monday first.
        var xp: [Int]
        var lessons: Int
        var lastWeekXp: Int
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
    var cardsDue: Int
    /// Cards due on `day` and on each of the days after it, if nothing more is reviewed.
    let cardsDueByDay: [Int]
    let nextLesson: Lesson?
    var quests: [Quest]
    /// Both are missing in a snapshot written by an app from before the large widgets.
    let regions: [Region]?
    var week: Week?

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

    /// Unfinished quests first, otherwise in the app's order: not all of them fit in the widget.
    var questsByUrgency: [Quest] {
        quests.filter { $0.progress < $0.target } + quests.filter { $0.progress >= $0.target }
    }

    /// Whole days between two yyyy-MM-dd strings.
    private static func days(from start: String, to end: String) -> Int {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC") ?? .current
        func date(_ text: String) -> Date? {
            let parts = text.split(separator: "-").compactMap { Int($0) }
            guard parts.count == 3 else { return nil }
            return calendar.date(from: DateComponents(year: parts[0], month: parts[1], day: parts[2]))
        }
        guard let first = date(start), let last = date(end) else { return 0 }
        return calendar.dateComponents([.day], from: first, to: last).day ?? 0
    }

    /// The Monday of the week a yyyy-MM-dd day is in.
    static func monday(of day: String) -> String? {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC") ?? .current
        let parts = day.split(separator: "-").compactMap { Int($0) }
        guard parts.count == 3,
              let date = calendar.date(from: DateComponents(year: parts[0], month: parts[1], day: parts[2])),
              // Sunday is 1.
              let monday = calendar.date(byAdding: .day, value: -((calendar.component(.weekday, from: date) + 5) % 7), to: date)
        else { return nil }
        return dayString(monday, timeZone: calendar.timeZone)
    }

    /// The numbers as they stand on a given day, without the app having run since.
    func on(day other: String) -> Snapshot {
        var result = self
        if other > day {
            // Past the last day counted, the last count stands: cards stay due until reviewed.
            if !cardsDueByDay.isEmpty {
                let ahead = Snapshot.days(from: day, to: other)
                result.cardsDue = cardsDueByDay[max(0, min(ahead, cardsDueByDay.count - 1))]
            }
            result.practisedToday = false
            result.quests = quests.map { quest in
                var reset = quest
                reset.progress = 0
                return reset
            }
        }
        if let week, let monday = Snapshot.monday(of: other), monday > week.start {
            // A new week starts empty; last week's total stands only if the counted week was the one before.
            let followsOn = Snapshot.days(from: week.start, to: monday) == 7
            result.week = Week(start: monday, xp: Array(repeating: 0, count: 7), lessons: 0,
                               lastWeekXp: followsOn ? week.xp.reduce(0, +) : 0)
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
