using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> React() => new()
    {
        ["react/components-and-jsx"] = Q(
            "What must a component name start with, to be used as a tag?",
            null,
            ["The word component", "A lowercase letter", "A capital letter", "An underscore"], 2,
            "Compare <div> with your own tags.",
            "React treats lowercase tags as HTML elements and capitalised ones as components."),
        ["react/props"] = Q(
            "What does this show?",
            "function Hi({ name = \"friend\" }) {\n  return <p>Hi, {name}</p>;\n}\n\n<Hi />",
            ["Hi, friend", "Hi, undefined", "Hi, name", "Nothing"], 0,
            "No name prop is passed.",
            "A default value in the destructuring is used when the prop is left out."),
        ["react/lists-and-keys"] = Q(
            "Why does each item in a list need a key?",
            null,
            ["To sort the items", "So React can tell the items apart between renders", "To style each item", "To make the list scroll"], 1,
            "Think about what happens when the order changes.",
            "Keys let React match each element with the same item in the next render."),
        ["react/events"] = Q(
            "What is wrong with this button?",
            "<button onClick={save()}>Save</button>",
            ["The prop should be onclick", "A button cannot have a handler", "The braces should be quotes", "save runs during rendering, not on click"], 3,
            "Look at the parentheses.",
            "save() calls the function right away. Pass save itself, or an arrow function."),
        ["react/state"] = Q(
            "count is 0. What is it after one click?",
            "onClick={() => {\n  setCount(count + 1);\n  setCount(count + 1);\n}}",
            ["0", "1", "2", "It throws an error"], 1,
            "count does not change within one render.",
            "Both calls compute 0 + 1, so the next render has 1."),
        ["react/conditional-rendering"] = Q(
            "What does this show when items is an empty array?",
            "<div>{items.length && <List />}</div>",
            ["Nothing", "false", "0", "An empty list"], 2,
            "What does && return when the left side is 0?",
            "items.length is 0, and React renders the number 0."),
        ["react/controlled-forms"] = Q(
            "An input has value={name} but no onChange. What happens when you type?",
            null,
            ["The text does not change", "The state updates by itself", "The page reloads", "The field is cleared"], 0,
            "React decides what the field shows.",
            "The field keeps showing the state value, which nothing updates."),
        ["react/updating-objects-and-arrays"] = Q(
            "Which line adds \"c\" to the array in state correctly?",
            null,
            ["list.push(\"c\"); setList(list);", "setList(list.push(\"c\"));", "list[list.length] = \"c\";", "setList([...list, \"c\"]);"], 3,
            "React needs a new array.",
            "Spreading into a new array leaves the old one untouched."),
        ["react/sharing-state"] = Q(
            "Two sibling components need the same value. What do you do?",
            null,
            ["Give each its own state", "Move the state to their common parent", "Store it in a global variable", "Let one read the other's state"], 1,
            "Props only flow downwards.",
            "The parent owns the state and passes it to both as props."),
        ["react/effects"] = Q(
            "When does this effect run again?",
            "useEffect(() => {\n  document.title = name;\n}, [name]);",
            ["When name has changed", "After every render", "Only once, ever", "Before each render"], 0,
            "Look at the dependency array.",
            "After the first render, React re-runs it only when a dependency differs."),
        ["react/reducers"] = Q(
            "What does dispatch({ type: \"add\" }) do?",
            null,
            ["Sets the state to the object", "Calls the component directly", "Sends the action to the reducer, which returns the next state", "Adds a property to the state"], 2,
            "The reducer decides.",
            "React calls the reducer with the current state and the action."),
        ["react/context"] = Q(
            "What does context let you avoid?",
            null,
            ["Writing components", "Using state", "Using keys in lists", "Passing props through every level in between"], 3,
            "Think of data needed deep in the tree.",
            "A provider offers a value that any component below can read."),
        ["react/custom-hooks"] = Q(
            "Two components use the same custom hook. Do they share its state?",
            null,
            ["No, each call has its own state", "Yes, always", "Only if they are siblings", "Only with the same arguments"], 0,
            "A hook is a function that calls useState.",
            "A custom hook shares logic; each call creates separate state."),
    };
}
