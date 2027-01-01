import SwiftUI
import UIKit
import WidgetKit

/// CI only: draws every widget to a PNG in Documents/snapshots, checks the day rules and quits.
@main
struct SnapshotApp: App {
    var body: some Scene {
        WindowGroup {
            Color.clear.onAppear { Snapshots.run() }
        }
    }
}

@MainActor
enum Snapshots {
    static func run() {
        let folder = URL.documentsDirectory.appending(path: "snapshots")
        do {
            try FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
            checkDayRules()
            checkFonts()
            try draw(into: folder)
            print("SNAPSHOTS DONE")
            exit(0)
        } catch {
            fail("\(error)")
        }
    }

    private static func fail(_ message: String) -> Never {
        print("SNAPSHOTS FAILED \(message)")
        exit(1)
    }

    private static func check(_ condition: Bool, _ message: String) {
        if !condition { fail(message) }
    }

    private static func checkDayRules() {
        guard let snapshot = Snapshot.decode(Sample.json(day: "2026-12-30", streakEnds: "2026-12-31", practised: true))
        else { fail("the sample does not decode") }
        let same = snapshot.on(day: "2026-12-30")
        check(same.practisedToday && same.streak == 7 && same.quests[1].progress == 1, "same day changed")
        let next = snapshot.on(day: "2026-12-31")
        check(!next.practisedToday && next.streak == 7 && next.quests[1].progress == 0, "next day")
        check(snapshot.on(day: "2027-01-01").streak == 0, "streak did not run out")
        check(same.cardsDue == 5 && next.cardsDue == 6, "cards due the next day")
        check(snapshot.on(day: "2027-01-02").cardsDue == 8, "cards due across the new year")
        check(snapshot.on(day: "2027-02-01").cardsDue == 11, "cards due past the last day counted")
        check(same.questsByUrgency.map(\.target) == [2, 100, 3, 1], "finished quests are not last")
        check(Snapshot.monday(of: "2027-01-03") == "2026-12-28", "monday of a Sunday")
        check(Snapshot.monday(of: "2027-01-04") == "2027-01-04", "monday of a Monday")
        check(same.week?.xp.reduce(0, +) == 480 && same.regions?.count == 11, "week or regions missing")
        check(snapshot.on(day: "2027-01-03").week?.lessons == 6, "Sunday is in the same week")
        let monday = snapshot.on(day: "2027-01-04").week
        check(monday?.xp.reduce(0, +) == 0 && monday?.lessons == 0 && monday?.lastWeekXp == 480, "new week")
        check(snapshot.on(day: "2027-01-11").week?.lastWeekXp == 0, "a skipped week")
        let utc = TimeZone(identifier: "UTC")!
        check(Snapshot.dayString(Date(timeIntervalSince1970: 0), timeZone: utc) == "1970-01-01", "day format")
        check(DeepLink.open("/lesson/8").absoluteString == "codequest://open?route=/lesson/8", "link")
    }

    private static func checkFonts() {
        for name in ["Gabarito-Bold", "Gabarito-ExtraBold", "HankenGrotesk-Regular", "HankenGrotesk-SemiBold"] {
            check(UIFont(name: name, size: 12) != nil, "font \(name) did not load")
        }
        for name in ["Lint", "LintPoint", "Flame"] {
            check(UIImage(named: name) != nil, "picture \(name) is missing")
        }
    }

    private static func draw(into folder: URL) throws {
        let day = Snapshot.dayString(Date())
        func model(_ language: String, practised: Bool = false, hasHero: Bool = true) -> WidgetModel {
            WidgetModel(snapshot: Snapshot.decode(Sample.json(
                language: language, day: day, streakEnds: day, practised: practised, hasHero: hasHero)), date: Date())
        }
        let states: [(String, WidgetModel)] = [
            ("en", model("en")), ("da", model("da")),
            ("done", model("en", practised: true)), ("empty", model("en", hasHero: false)),
        ]
        // The sizes of a 393 pt wide iPhone.
        let small = CGSize(width: 158, height: 158)
        let medium = CGSize(width: 338, height: 158)
        let large = CGSize(width: 338, height: 354)
        for (state, model) in states {
            for scheme in [ColorScheme.light, ColorScheme.dark] {
                let name = "\(state)-\(scheme == .dark ? "dark" : "light")"
                try save(StreakView(model: model), Theme.bg, small, scheme, folder, "streak-\(name)")
                try save(CardsView(model: model), CardsView.background(model), small, scheme, folder, "cards-\(name)")
                try save(LessonView(model: model), LessonView.background(model), medium, scheme, folder, "lesson-\(name)")
                try save(QuestsView(model: model), Theme.bg, medium, scheme, folder, "quests-\(name)")
                try save(RegionsView(model: model), Theme.bg, large, scheme, folder, "regions-\(name)")
                try save(WeekView(model: model), Theme.bg, large, scheme, folder, "week-\(name)")
            }
            // The Lock Screen draws in white on the wallpaper; this only shows the layout.
            let wallpaper = Color(red: 0.23, green: 0.18, blue: 0.33)
            try save(CircularStreakView(model: model).background(Color.white.opacity(0.18), in: Circle()),
                     wallpaper, CGSize(width: 76, height: 76), .dark, folder, "lock-circular-\(state)")
            try save(RectangularLessonView(model: model).padding(.horizontal, 8),
                     wallpaper, CGSize(width: 172, height: 76), .dark, folder, "lock-rectangular-\(state)")
        }
    }

    private static func save(_ view: some View, _ background: Color, _ size: CGSize, _ scheme: ColorScheme,
                             _ folder: URL, _ name: String) throws {
        var png: Data?
        UITraitCollection(userInterfaceStyle: scheme == .dark ? .dark : .light).performAsCurrent {
            let renderer = ImageRenderer(content: view
                .frame(width: size.width, height: size.height)
                .background(background)
                .clipShape(RoundedRectangle(cornerRadius: min(22, size.height / 2)))
                .foregroundStyle(scheme == .dark ? Color.white : Color.black)
                .environment(\.colorScheme, scheme))
            renderer.scale = 3
            png = renderer.uiImage?.pngData()
        }
        guard let png else { fail("could not draw \(name)") }
        try png.write(to: folder.appending(path: "\(name).png"))
    }
}
