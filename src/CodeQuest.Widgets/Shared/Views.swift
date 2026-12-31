import SwiftUI
import WidgetKit

// The pictures of the widgets, without WidgetKit's wrapping, so that SnapshotHost can draw them too.
// The system's content margins are off: each view sets its own padding.

/// Shown until the app has written a snapshot.
struct EmptyStateView: View {
    let language: Language
    var drawing = true

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            Text("CodeQuest").font(Theme.display(14))
            Text(language.openApp).font(Theme.sans(12)).foregroundStyle(Theme.textMuted)
            Spacer(minLength: 0)
            if drawing {
                HStack {
                    Spacer()
                    Drawing(name: "Lint", width: 62)
                }
            }
        }
        .foregroundStyle(Theme.text)
        .padding(14)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
    }
}

struct StreakView: View {
    let model: WidgetModel

    var body: some View {
        if let data = model.data {
            ZStack(alignment: .bottomTrailing) {
                Drawing(name: "Lint", width: 54).padding(.trailing, 8).padding(.bottom, 8)
                VStack(alignment: .leading, spacing: 0) {
                    HStack(spacing: 7) {
                        Drawing(name: "Flame", width: 27)
                        Text("\(data.streak)")
                            .font(Theme.display(42, heavy: true))
                            .minimumScaleFactor(0.5)
                            .lineLimit(1)
                    }
                    Text(model.language.dayStreak(data.streak)).font(Theme.display(14))
                    Text(data.practisedToday ? model.language.doneToday : model.language.notDoneToday)
                        .font(Theme.sans(12, bold: data.practisedToday))
                        .foregroundStyle(data.practisedToday ? Theme.green : Theme.redText)
                        .lineLimit(1)
                        .minimumScaleFactor(0.8)
                        .padding(.top, 6)
                }
                .foregroundStyle(Theme.text)
                .padding(14)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            }
        } else {
            EmptyStateView(language: model.language)
        }
    }
}

struct CardsView: View {
    let model: WidgetModel

    var body: some View {
        if let data = model.data {
            ZStack(alignment: .bottomTrailing) {
                Drawing(name: "LintPoint", width: 80).padding(.trailing, 6).padding(.bottom, 4)
                VStack(alignment: .leading, spacing: 0) {
                    Text(model.language.review).font(Theme.display(14))
                    Text("\(data.cardsDue)")
                        .font(Theme.display(42, heavy: true))
                        .minimumScaleFactor(0.5)
                        .lineLimit(1)
                        .padding(.top, 6)
                    Text(model.language.cardsAreDue(data.cardsDue))
                        .font(Theme.sans(12))
                        .lineLimit(1)
                        .minimumScaleFactor(0.8)
                }
                .foregroundStyle(Theme.text)
                .padding(14)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            }
        } else {
            EmptyStateView(language: model.language)
        }
    }

    static func background(_ model: WidgetModel) -> Color {
        model.data == nil ? Theme.bg : Theme.goodField
    }
}

struct LessonView: View {
    let model: WidgetModel

    var body: some View {
        if let data = model.data {
            let slug = data.nextLesson?.regionSlug ?? "python"
            ZStack(alignment: .bottomTrailing) {
                Drawing(name: "Lint", width: 100).padding(.trailing, 12).padding(.bottom, 6)
                VStack(alignment: .leading, spacing: 1) {
                    if let lesson = data.nextLesson {
                        Text(model.language.regionLesson(lesson.region, lesson.index, of: lesson.total))
                            .font(Theme.sans(12))
                            .lineLimit(1)
                        Text(lesson.title)
                            .font(Theme.display(20, heavy: true))
                            .lineLimit(2)
                            .minimumScaleFactor(0.8)
                        Spacer(minLength: 0)
                        Text(model.language.keepDigging)
                            .font(Theme.display(13))
                            .foregroundStyle(Theme.sky(slug))
                            .padding(.horizontal, 16)
                            .padding(.vertical, 8)
                            .background(Theme.skyInk(slug), in: UnevenRoundedRectangle(
                                topLeadingRadius: 14, bottomLeadingRadius: 3,
                                bottomTrailingRadius: 14, topTrailingRadius: 14))
                    } else {
                        Text(model.language.allCleared).font(Theme.display(20, heavy: true))
                        Spacer(minLength: 0)
                    }
                }
                .foregroundStyle(Theme.skyInk(slug))
                .padding(16)
                // Leaves room for Lint.
                .padding(.trailing, 92)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            }
        } else {
            EmptyStateView(language: model.language)
        }
    }

    static func background(_ model: WidgetModel) -> Color {
        guard let data = model.data else { return Theme.bg }
        return Theme.sky(data.nextLesson?.regionSlug ?? "python")
    }
}

struct QuestsView: View {
    let model: WidgetModel

    var body: some View {
        if let data = model.data {
            VStack(alignment: .leading, spacing: 0) {
                Text(model.language.today).font(Theme.display(15))
                    .padding(.bottom, 4)
                if data.quests.isEmpty {
                    Text(model.language.noQuests).font(Theme.sans(13)).foregroundStyle(Theme.textMuted)
                }
                ForEach(Array(data.questsByUrgency.prefix(3).enumerated()), id: \.offset) { index, quest in
                    if index > 0 {
                        Rectangle().fill(Theme.rule).frame(height: 1)
                    }
                    row(quest).frame(maxHeight: 32)
                }
                Spacer(minLength: 0)
            }
            .foregroundStyle(Theme.text)
            .padding(.horizontal, 16)
            .padding(.vertical, 14)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        } else {
            EmptyStateView(language: model.language)
        }
    }

    private func row(_ quest: Snapshot.Quest) -> some View {
        let share = quest.target > 0 ? min(1, max(0, CGFloat(quest.progress) / CGFloat(quest.target))) : 0
        return HStack(spacing: 8) {
            Text(quest.title)
                .font(Theme.sans(13))
                .lineLimit(1)
                .minimumScaleFactor(0.75)
            Spacer(minLength: 0)
            ZStack(alignment: .leading) {
                Capsule().fill(Theme.track)
                Capsule().fill(Theme.green).frame(width: 100 * share).widgetAccentable()
            }
            .frame(width: 100, height: 8)
            .accessibilityHidden(true)
            Text("\(quest.progress)/\(quest.target)")
                .font(Theme.sans(13))
                .monospacedDigit()
                // Room for "100/100", which must not wrap.
                .lineLimit(1)
                .fixedSize()
                .frame(width: 54, alignment: .trailing)
        }
    }
}

/// Lock Screen, circular. The system draws it in one colour.
struct CircularStreakView: View {
    let model: WidgetModel

    var body: some View {
        VStack(spacing: 0) {
            Image(systemName: "flame.fill").font(.system(size: 18)).widgetAccentable()
            if let data = model.data {
                Text("\(data.streak)")
                    .font(Theme.display(22, heavy: true))
                    .minimumScaleFactor(0.5)
                    .lineLimit(1)
            }
        }
        .padding(4)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(model.data.map { "\($0.streak) \(model.language.dayStreak($0.streak))" } ?? model.language.openApp)
    }
}

/// Lock Screen, rectangular.
struct RectangularLessonView: View {
    let model: WidgetModel

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            if let lesson = model.data?.nextLesson {
                Text(lesson.title).font(Theme.display(15)).widgetAccentable()
                Text(model.language.lesson(lesson.index, of: lesson.total)).font(Theme.sans(12))
                Text(lesson.region).font(Theme.sans(12))
            } else {
                Text("CodeQuest").font(Theme.display(15)).widgetAccentable()
                Text(model.data == nil ? model.language.openApp : model.language.allCleared)
                    .font(Theme.sans(12))
                    .lineLimit(2)
            }
        }
        .lineLimit(1)
        .minimumScaleFactor(0.8)
        .frame(maxWidth: .infinity, alignment: .leading)
    }
}
