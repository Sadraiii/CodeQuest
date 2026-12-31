import Foundation

/// The widgets' own words, in the language the learner picked in the app. Quest, region and
/// lesson names arrive in the snapshot, already translated.
enum Language {
    case english, danish

    init(code: String) {
        self = code.hasPrefix("da") ? .danish : .english
    }

    private func pick(_ english: String, _ danish: String) -> String {
        self == .danish ? danish : english
    }

    var doneToday: String { pick("Done today", "Klaret i dag") }
    var notDoneToday: String { pick("Not done today", "Ikke klaret i dag") }
    var review: String { pick("Review", "Repetition") }
    var keepDigging: String { pick("Keep digging", "Grav videre") }
    var today: String { pick("Today", "I dag") }
    var openApp: String { pick("Open CodeQuest to start", "Åbn CodeQuest for at starte") }
    var allCleared: String { pick("Every lesson cleared", "Alle lektioner gennemført") }
    var noQuests: String { pick("No quests today", "Ingen missioner i dag") }

    var streakName: String { "Streak" }
    var streakAbout: String { pick("Your streak, and whether today is done.", "Din streak, og om du har øvet dig i dag.") }
    var cardsName: String { pick("Cards due", "Kort til repetition") }
    var cardsAbout: String { pick("Cards waiting for review.", "Kort, der venter på at blive repeteret.") }
    var lessonName: String { pick("Next lesson", "Næste lektion") }
    var lessonAbout: String { pick("The lesson you are on.", "Den lektion, du er nået til.") }
    var questsName: String { pick("Today's quests", "Dagens missioner") }
    var questsAbout: String { pick("How far you are with today's quests.", "Hvor langt du er med dagens missioner.") }

    /// Follows the number: "1 dags streak", "7 dages streak".
    func dayStreak(_ count: Int) -> String {
        pick("day streak", count == 1 ? "dags streak" : "dages streak")
    }

    func cardsAreDue(_ count: Int) -> String {
        count == 1 ? pick("card is due", "kort skal repeteres") : pick("cards are due", "kort skal repeteres")
    }

    func lesson(_ index: Int, of total: Int) -> String {
        pick("Lesson \(index) of \(total)", "Lektion \(index) af \(total)")
    }

    func regionLesson(_ region: String, _ index: Int, of total: Int) -> String {
        pick("\(region), lesson \(index) of \(total)", "\(region), lektion \(index) af \(total)")
    }
}
