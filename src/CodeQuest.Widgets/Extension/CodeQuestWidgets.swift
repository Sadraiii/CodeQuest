import SwiftUI
import WidgetKit

struct Entry: TimelineEntry {
    let date: Date
    let model: WidgetModel
}

/// One entry for now and one for each of the next local midnights, when "done today" and the
/// quests start over and a streak may run out. The app asks for a new timeline when it saves.
struct Provider: TimelineProvider {
    func placeholder(in context: Context) -> Entry {
        entry(Sample.snapshot(), at: Date())
    }

    func getSnapshot(in context: Context, completion: @escaping (Entry) -> Void) {
        let stored = Snapshot.load()
        // The widget gallery shows made-up progress rather than an empty box.
        completion(entry(context.isPreview && stored?.hasHero != true ? Sample.snapshot() : stored, at: Date()))
    }

    func getTimeline(in context: Context, completion: @escaping (Timeline<Entry>) -> Void) {
        let stored = Snapshot.load()
        let now = Date()
        var entries = [entry(stored, at: now)]
        let calendar = Calendar.current
        var day = calendar.startOfDay(for: now)
        for _ in 0..<7 {
            guard let next = calendar.date(byAdding: .day, value: 1, to: day) else { break }
            day = calendar.startOfDay(for: next)
            entries.append(entry(stored, at: day))
        }
        completion(Timeline(entries: entries, policy: .atEnd))
    }

    private func entry(_ snapshot: Snapshot?, at date: Date) -> Entry {
        Entry(date: date, model: WidgetModel(snapshot: snapshot, date: date))
    }
}

/// The language of the names in the widget gallery.
private var galleryLanguage: Language {
    WidgetModel(snapshot: Snapshot.load(), date: Date()).language
}

struct StreakWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestStreak", provider: Provider()) { entry in
            StreakView(model: entry.model)
                .widgetURL(DeepLink.open("/"))
                .containerBackground(Theme.bg, for: .widget)
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.streakName))
        .description(Text(verbatim: galleryLanguage.streakAbout))
        .supportedFamilies([.systemSmall])
        .contentMarginsDisabled()
    }
}

struct CardsWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestCards", provider: Provider()) { entry in
            CardsView(model: entry.model)
                .widgetURL(DeepLink.open("/review"))
                .containerBackground(CardsView.background(entry.model), for: .widget)
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.cardsName))
        .description(Text(verbatim: galleryLanguage.cardsAbout))
        .supportedFamilies([.systemSmall])
        .contentMarginsDisabled()
    }
}

struct LessonWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestLesson", provider: Provider()) { entry in
            LessonView(model: entry.model)
                .widgetURL(DeepLink.open(entry.model.data?.nextLesson?.route ?? "/"))
                .containerBackground(LessonView.background(entry.model), for: .widget)
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.lessonName))
        .description(Text(verbatim: galleryLanguage.lessonAbout))
        .supportedFamilies([.systemMedium])
        .contentMarginsDisabled()
    }
}

struct QuestsWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestQuests", provider: Provider()) { entry in
            QuestsView(model: entry.model)
                .widgetURL(DeepLink.open("/quests"))
                .containerBackground(Theme.bg, for: .widget)
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.questsName))
        .description(Text(verbatim: galleryLanguage.questsAbout))
        .supportedFamilies([.systemMedium])
        .contentMarginsDisabled()
    }
}

struct RegionsWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestRegions", provider: Provider()) { entry in
            RegionsView(model: entry.model)
                .widgetURL(DeepLink.open("/learn"))
                .containerBackground(Theme.bg, for: .widget)
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.regionsName))
        .description(Text(verbatim: galleryLanguage.regionsAbout))
        .supportedFamilies([.systemLarge])
        .contentMarginsDisabled()
    }
}

struct WeekWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestWeek", provider: Provider()) { entry in
            WeekView(model: entry.model)
                .widgetURL(DeepLink.open("/league"))
                .containerBackground(Theme.bg, for: .widget)
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.weekName))
        .description(Text(verbatim: galleryLanguage.weekAbout))
        .supportedFamilies([.systemLarge])
        .contentMarginsDisabled()
    }
}

struct LockStreakWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestLockStreak", provider: Provider()) { entry in
            ZStack {
                AccessoryWidgetBackground()
                CircularStreakView(model: entry.model)
            }
            .widgetURL(DeepLink.open("/"))
            .containerBackground(for: .widget) { Color.clear }
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.streakName))
        .description(Text(verbatim: galleryLanguage.streakAbout))
        .supportedFamilies([.accessoryCircular])
    }
}

struct LockLessonWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "CodeQuestLockLesson", provider: Provider()) { entry in
            RectangularLessonView(model: entry.model)
                .widgetURL(DeepLink.open(entry.model.data?.nextLesson?.route ?? "/"))
                .containerBackground(for: .widget) { Color.clear }
        }
        .configurationDisplayName(Text(verbatim: galleryLanguage.lessonName))
        .description(Text(verbatim: galleryLanguage.lessonAbout))
        .supportedFamilies([.accessoryRectangular])
    }
}

@main
struct CodeQuestWidgets: WidgetBundle {
    var body: some Widget {
        StreakWidget()
        CardsWidget()
        LessonWidget()
        QuestsWidget()
        RegionsWidget()
        WeekWidget()
        LockStreakWidget()
        LockLessonWidget()
    }
}
