import SwiftUI
import WidgetKit

/// Colours and pictures come from Resources/Assets.xcassets, made from app.css and ArtSheet.razor
/// by tools/mobile/render_widget_assets.py.
enum Theme {
    static let bg = Color("Bg")
    static let text = Color("Text")
    static let textMuted = Color("TextMuted")
    static let redText = Color("RedText")
    static let green = Color("Green")
    static let track = Color("Track")
    static let rule = Color("Rule")
    static let goodField = Color("GoodField")

    static func sky(_ slug: String) -> Color { Color("Sky" + region(slug)) }
    static func skyInk(_ slug: String) -> Color { Color("SkyInk" + region(slug)) }

    private static func region(_ slug: String) -> String {
        switch slug {
        case "csharp": return "Csharp"
        case "blazor": return "Blazor"
        case "rest-apis": return "RestApis"
        case "cybersecurity": return "Cybersecurity"
        case "machine-learning": return "MachineLearning"
        case "algorithms": return "Algorithms"
        case "architecture": return "Architecture"
        case "networking": return "Networking"
        case "git-docker-cloud": return "GitDockerCloud"
        case "sql": return "Sql"
        case "javascript": return "Javascript"
        case "html-css": return "HtmlCss"
        case "react": return "React"
        default: return "Python"
        }
    }

    // Fixed sizes: a widget can't scroll, so large text settings must not push things out of it.
    static func display(_ size: CGFloat, heavy: Bool = false) -> Font {
        .custom(heavy ? "Gabarito-ExtraBold" : "Gabarito-Bold", fixedSize: size)
    }

    static func sans(_ size: CGFloat, bold: Bool = false) -> Font {
        .custom(bold ? "HankenGrotesk-SemiBold" : "HankenGrotesk-Regular", fixedSize: size)
    }
}

/// A drawing at a given width, kept in its own colours when the Home Screen is tinted.
struct Drawing: View {
    let name: String
    let width: CGFloat

    var body: some View {
        picture
            .aspectRatio(contentMode: .fit)
            .frame(width: width)
            .accessibilityHidden(true)
    }

    private var picture: some View {
        if #available(iOS 18.0, *) {
            return AnyView(Image(name).resizable().widgetAccentedRenderingMode(.fullColor))
        }
        return AnyView(Image(name).resizable())
    }
}
