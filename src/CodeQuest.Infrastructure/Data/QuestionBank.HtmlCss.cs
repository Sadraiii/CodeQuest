using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> HtmlCss() => new()
    {
        ["html-css/your-first-page"] = Q(
            "Which part of an HTML document holds what the visitor sees in the window?",
            null,
            ["<body>", "<head>", "<title>", "<meta>"], 0,
            "Think of the head and the body.",
            "The body holds the content of the page. The head holds information about it."),
        ["html-css/headings-and-text"] = Q(
            "How does the browser show this paragraph in a wide window?",
            "<p>one\n\n   two</p>",
            ["one two, on one line", "one and two with an empty line between", "onetwo, with no space", "one and two on two lines"], 0,
            "What happens to extra spaces and line breaks?",
            "Runs of spaces and line breaks collapse into one space."),
        ["html-css/links-and-images"] = Q(
            "Which attribute gives an image its text for screen readers?",
            null,
            ["alt", "src", "href", "width"], 0,
            "It is short for \"alternative\".",
            "The alt attribute is the text used when the image can't be seen."),
        ["html-css/lists-and-tables"] = Q(
            "Which element is a header cell in a table?",
            null,
            ["<th>", "<td>", "<tr>", "<thead>"], 0,
            "It is a cell, not a row or a group.",
            "<th> is a header cell. <thead> groups the header rows."),
        ["html-css/forms"] = Q(
            "What is needed for a field's value to be sent with its form?",
            null,
            ["A name attribute", "A placeholder attribute", "A class attribute", "A label element"], 0,
            "Which attribute becomes the key?",
            "The name is the key the value is sent under. A field without one is left out."),
        ["html-css/semantic-html"] = Q(
            "Which element is meant for the main sets of links of a site?",
            null,
            ["<nav>", "<main>", "<aside>", "<div>"], 0,
            "It is short for \"navigation\".",
            "<nav> marks a section of navigation links, so screen reader users can jump to it."),
        ["html-css/css-selectors"] = Q(
            "Which colour does the paragraph get?",
            "<p id=\"intro\" class=\"lead\">Hi</p>\n\n#intro { color: green; }\n.lead { color: red; }\np { color: blue; }",
            ["Green", "Red", "Blue", "Black"], 0,
            "Order matters only between equally specific selectors.",
            "An id selector is more specific than a class or a type selector, so it wins."),
        ["html-css/colours-and-type"] = Q(
            "Which colour is rgb(0, 0, 255)?",
            null,
            ["Blue", "Red", "Green", "White"], 0,
            "The order is red, green, blue.",
            "Only the third channel, blue, is turned up."),
        ["html-css/box-model"] = Q(
            "How wide is this box on screen?",
            ".box {\n  width: 100px;\n  padding: 20px;\n  border: 5px solid black;\n}",
            ["150px", "100px", "125px", "140px"], 0,
            "By default, width is only the content.",
            "100 for the content, 20 of padding and 5 of border on each side make 150px."),
        ["html-css/flexbox"] = Q(
            "With flex-direction: column, which direction does justify-content work in?",
            null,
            ["Vertically", "Horizontally", "Diagonally", "In neither direction"], 0,
            "It follows the main axis.",
            "In a column the main axis is vertical, and justify-content works along it."),
        ["html-css/grid"] = Q(
            "How wide is each column?",
            ".grid {\n  display: grid;\n  width: 420px;\n  grid-template-columns: repeat(2, 1fr);\n  gap: 20px;\n}",
            ["200px", "210px", "220px", "190px"], 0,
            "Take the gap away first.",
            "420px minus a 20px gap leaves 400px, shared by two columns."),
        ["html-css/responsive-design"] = Q(
            "When does the rule inside this media query apply?",
            "@media (min-width: 700px) {\n  nav { display: flex; }\n}",
            ["When the viewport is 700px wide or more", "When the viewport is narrower than 700px", "Only when the viewport is exactly 700px wide", "When the nav element is 700px wide"], 0,
            "Read min-width as \"at least\".",
            "A min-width query holds from that width of the viewport and up."),
        ["html-css/accessibility"] = Q(
            "What should the alt text of a purely decorative image be?",
            null,
            ["Empty, as in alt=\"\"", "The file name", "The word decoration", "No alt attribute at all"], 0,
            "A screen reader should skip it.",
            "An empty alt tells screen readers to ignore the image."),
    };
}
