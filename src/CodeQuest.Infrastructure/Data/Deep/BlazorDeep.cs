using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data.Deep;

/// <summary>The Master's Foundry: the deeper blazor lessons and their trial questions.</summary>
internal static class BlazorDeep
{
    public static IReadOnlyList<DeepLesson> Lessons =>
    [
        new("component-lifecycle", "Component Lifecycle in Depth", "Initialization, parameters, rendering and cleanup.", Difficulty.Intermediate,
            QuestionBank.Q(
                "In an app with global interactivity, a page at /hero/{Id:int} loads the hero in OnInitializedAsync. What happens on navigating from /hero/1 to /hero/2?",
                null,
                ["The component is recreated and loads hero 2", "The same instance is reused and still shows hero 1", "Blazor throws an exception", "OnInitializedAsync runs twice for hero 2"], 1,
                "Think about which lifecycle methods have already run by then.",
                "Blazor reuses the component, so initialization doesn't run again. Load data that depends on parameters in OnParametersSetAsync.")),

        new("component-communication", "Component Communication", "EventCallback, two-way binding and cascading values.", Difficulty.Intermediate,
            QuestionBank.Q(
                "Which parameters make @bind-Level=\"level\" work on a child component?",
                null,
                ["Level and LevelChanged", "Level and OnLevel", "Value and Changed", "BindLevel and LevelEvent"], 0,
                "Think of the naming pattern behind @bind-Value.",
                "@bind-Level needs a Level parameter and an EventCallback parameter named LevelChanged with the same type.")),

        new("state-management", "State Management", "Scoped state, the URL, browser storage and PersistentState.", Difficulty.Advanced,
            QuestionBank.Q(
                "In an Interactive Server app, what goes wrong with this service?",
                "public static class Cart\n{\n    public static List<string> Items = [];\n}",
                ["Every user shares the same cart", "Each user gets two carts", "It doesn't compile", "The cart is emptied on every render"], 0,
                "How many copies of a static field does one server process have?",
                "A static field is one value for the whole process, so all users read and write the same list. Use a scoped service.")),

        new("authentication", "Authentication and Authorization", "Protect pages, parts of pages and the work behind them.", Difficulty.Advanced,
            QuestionBank.Q(
                "A delete button is wrapped in <AuthorizeView Roles=\"Admin\">. Where must the permission also be checked?",
                null,
                ["Nowhere, hiding it is enough", "In the service or API that performs the delete", "In the CSS", "In OnAfterRender"], 1,
                "Hiding something only changes what is drawn.",
                "AuthorizeView controls the UI. The operation itself must check the user's permission on the server.")),

        new("performance-and-deployment", "Performance and Deployment", "Render less, virtualize long lists and run Blazor in production.", Difficulty.Advanced,
            QuestionBank.Q(
                "Which component renders only the visible rows of a long list?",
                null,
                ["CascadingValue", "Virtualize", "DynamicComponent", "ErrorBoundary"], 1,
                "Think about what happens to the rows you never scroll to.",
                "Virtualize renders the items around the visible area and uses spacers for the rest.")),
    ];
}
