import Foundation

/// The made-up progress of the design picture, for the widget gallery and the CI screenshots.
enum Sample {
    static func json(language: String = "en", day: String, streakEnds: String, practised: Bool = false,
                     hasHero: Bool = true) -> Data {
        let danish = language == "da"
        let region = danish ? "Slangeskoven" : "Serpent Woods"
        let quests = danish ? ["Opvarmning", "Dobbelt op", "XP-jæger", "Slib klingen"]
            : ["Warm-up", "Double down", "XP hunter", "Sharpen the blade"]
        let names = danish
            ? ["Slangeskoven", "C#-citadellet", "Blazor-havnen", "REST-ruten", "Lanterneborgen", "Maskinhallen"]
            : ["Serpent Woods", "C# Citadel", "Blazor Harbor", "REST Road", "Lantern Keep", "Machine Hall"]
        let slugs = ["python", "csharp", "blazor", "rest-apis", "cybersecurity", "machine-learning"]
        let done = [8, 5, 12, 2, 0, 1]
        // Eleven, as many as are planned, to show the widget copes.
        let regions = (0..<11).map {
            "{\"slug\":\"\(slugs[$0 % 6])\",\"name\":\"\(names[$0 % 6])\",\"done\":\(done[$0 % 6]),\"total\":12}"
        }.joined(separator: ",")
        let monday = Snapshot.monday(of: day) ?? day
        let text = """
        {"version":1,"language":"\(language)","day":"\(day)","hasHero":\(hasHero),"streak":7,
         "streakEnds":"\(streakEnds)","practisedToday":\(practised),"cardsDue":5,"cardsDueByDay":[5,6,6,8,8,9,9,11],
         "nextLesson":{"title":"Dictionaries & Sets","region":"\(region)","regionSlug":"python",
                       "index":8,"total":12,"route":"/lesson/8"},
         "quests":[{"title":"\(quests[0])","progress":1,"target":1},
                   {"title":"\(quests[1])","progress":1,"target":2},
                   {"title":"\(quests[2])","progress":40,"target":100},
                   {"title":"\(quests[3])","progress":0,"target":3}],
         "regions":[\(regions)],
         "week":{"start":"\(monday)","xp":[120,60,0,210,90,0,0],"lessons":6,"lastWeekXp":390}}
        """
        return Data(text.utf8)
    }

    static func snapshot() -> Snapshot? {
        let today = Snapshot.dayString(Date())
        let language = Locale.preferredLanguages.first?.hasPrefix("da") == true ? "da" : "en"
        return Snapshot.decode(json(language: language, day: today, streakEnds: today))
    }
}
