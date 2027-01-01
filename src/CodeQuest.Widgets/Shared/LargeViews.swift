import SwiftUI
import WidgetKit

// The large pictures. Like Views.swift, without WidgetKit's wrapping.

/// Every region and how far the hero is in it. One column while they fit, two after that.
struct RegionsView: View {
    let model: WidgetModel

    var body: some View {
        if let data = model.data, let regions = data.regions, !regions.isEmpty {
            let columns = regions.count > 7 ? 2 : 1
            let rows = (regions.count + columns - 1) / columns
            VStack(alignment: .leading, spacing: 0) {
                Text(model.language.regions).font(Theme.display(17)).padding(.bottom, 8)
                HStack(alignment: .top, spacing: 14) {
                    ForEach(0..<columns, id: \.self) { column in
                        VStack(spacing: 0) {
                            ForEach(0..<rows, id: \.self) { row in
                                let index = column * rows + row
                                Group {
                                    if index < regions.count {
                                        cell(regions[index])
                                    } else {
                                        Color.clear
                                    }
                                }
                                .frame(maxHeight: 46)
                            }
                        }
                    }
                }
                Spacer(minLength: 0)
            }
            .foregroundStyle(Theme.text)
            .padding(16)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        } else {
            // Nil data: no hero yet. No regions: the app hasn't written them since it was updated.
            EmptyStateView(language: model.language)
        }
    }

    private func cell(_ region: Snapshot.Region) -> some View {
        let share = region.total > 0 ? min(1, max(0, CGFloat(region.done) / CGFloat(region.total))) : 0
        return VStack(alignment: .leading, spacing: 3) {
            HStack(spacing: 4) {
                Text(region.name).font(Theme.sans(12, bold: true)).lineLimit(1).minimumScaleFactor(0.7)
                Spacer(minLength: 0)
                Text("\(region.done)/\(region.total)")
                    .font(Theme.sans(11))
                    .monospacedDigit()
                    .foregroundStyle(Theme.textMuted)
                    .fixedSize()
            }
            GeometryReader { space in
                ZStack(alignment: .leading) {
                    Capsule().fill(Theme.track)
                    Capsule().fill(Theme.green).frame(width: space.size.width * share).widgetAccentable()
                }
            }
            .frame(height: 7)
            .accessibilityHidden(true)
        }
        .accessibilityElement(children: .combine)
    }
}

/// XP for each day of the week, with the week's totals under it.
struct WeekView: View {
    let model: WidgetModel

    var body: some View {
        if let data = model.data, let week = data.week, week.xp.count == 7 {
            let total = week.xp.reduce(0, +)
            let best = max(week.xp.max() ?? 0, 1)
            VStack(alignment: .leading, spacing: 0) {
                Text(model.language.thisWeek).font(Theme.display(17))
                HStack(alignment: .firstTextBaseline, spacing: 5) {
                    Text("\(total)").font(Theme.display(42, heavy: true)).minimumScaleFactor(0.5).lineLimit(1)
                    Text("XP").font(Theme.display(16))
                    Spacer(minLength: 0)
                    Drawing(name: "Lint", width: 62)
                }
                HStack(alignment: .bottom, spacing: 8) {
                    ForEach(0..<7, id: \.self) { day in
                        VStack(spacing: 4) {
                            Text(week.xp[day] > 0 ? "\(week.xp[day])" : " ")
                                .font(Theme.sans(11))
                                .monospacedDigit()
                                .lineLimit(1)
                                .minimumScaleFactor(0.6)
                            Capsule()
                                .fill(week.xp[day] > 0 ? Theme.green : Theme.track)
                                .frame(height: week.xp[day] > 0 ? max(8, 92 * CGFloat(week.xp[day]) / CGFloat(best)) : 8)
                                .widgetAccentable()
                            Text(model.language.weekdayLetters[day]).font(Theme.sans(11, bold: true))
                        }
                        .frame(maxWidth: .infinity)
                    }
                }
                .frame(maxHeight: .infinity, alignment: .bottom)
                .padding(.top, 4)
                Rectangle().fill(Theme.rule).frame(height: 1).padding(.vertical, 10)
                HStack(spacing: 8) {
                    number(week.lessons, model.language.lessonsLabel)
                    number(week.xp.filter { $0 > 0 }.count, model.language.daysPractised)
                    number(week.lastWeekXp, model.language.lastWeek + " (XP)")
                }
            }
            .foregroundStyle(Theme.text)
            .padding(16)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        } else {
            EmptyStateView(language: model.language)
        }
    }

    private func number(_ value: Int, _ label: String) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            Text("\(value)").font(Theme.display(20, heavy: true)).lineLimit(1).minimumScaleFactor(0.6)
            Text(label).font(Theme.sans(11)).foregroundStyle(Theme.textMuted).lineLimit(1).minimumScaleFactor(0.7)
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .accessibilityElement(children: .combine)
    }
}
