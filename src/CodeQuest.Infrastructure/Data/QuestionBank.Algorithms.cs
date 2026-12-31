using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> Algorithms() => new()
    {
        ["algorithms/counting-steps"] = Q(
            "Roughly how many times does the inner line run when len(items) is 1,000?",
            """
                for a in items:
                    for b in items:
                        check(a, b)
                """,
            ["2,000", "1,000,000", "1,000", "10"], 1,
            "For each of the outer items, the inner loop goes through all of them.",
            "1,000 times 1,000 is 1,000,000. A loop inside a loop over the same list is O(n²)."),
        ["algorithms/arrays-and-lists"] = Q(
            "Which of these takes about the same time however long the Python list is?",
            null,
            ["items.insert(0, x)", "x in items", "items[i]", "sum(items)"], 2,
            "One of them jumps straight to a position.",
            "Indexing goes straight to the place. Inserting at the front moves every element, and searching or summing reads them."),
        ["algorithms/searching"] = Q(
            "A sorted list has 1,000 numbers. About how many does binary search look at, at most?",
            null,
            ["1,000", "500", "10", "2"], 2,
            "Every look throws away half of what is left.",
            "Halving 1,000 about ten times leaves one number, because 2 to the power 10 is 1,024."),
        ["algorithms/sorting"] = Q(
            "How does merge sort's running time grow with n?",
            null,
            ["O(n)", "O(n log n)", "O(n²)", "O(log n)"], 1,
            "It halves the list again and again, and merges everything on each level.",
            "There are about log n levels of halving, and merging a whole level takes n steps."),
        ["algorithms/hashing"] = Q(
            "What does this print?",
            """
                seen = {}
                for letter in "abba":
                    seen[letter] = seen.get(letter, 0) + 1
                print(seen)
                """,
            ["{'a': 1, 'b': 1}", "{'a': 2, 'b': 2}", "{'b': 2, 'a': 2}", "4"], 1,
            "get gives 0 the first time, and the dictionary keeps the order the keys arrived in.",
            "Each letter is counted twice, and 'a' was added before 'b'."),
        ["algorithms/stacks-and-queues"] = Q(
            "You push 1, 2 and 3 onto a stack and then pop once. What comes out?",
            null,
            ["1", "2", "3", "Nothing"], 2,
            "A stack is like a pile of plates.",
            "The last one in is the first one out. A queue would give 1."),
        ["algorithms/linked-lists"] = Q(
            "You already hold a node in the middle of a linked list. What does inserting after it cost?",
            null,
            ["The same few steps however long the list is", "One step for every node in the list", "One step for every node after it", "The list must be sorted first"], 0,
            "Only the links next to the place change.",
            "Point the new node at the next one and the current node at the new one. Nothing moves. Finding the node in the first place is what can be slow."),
        ["algorithms/recursion"] = Q(
            "What does f(3) return?",
            """
                def f(n):
                    if n == 0:
                        return 1
                    return n * f(n - 1)
                """,
            ["3", "6", "0", "1"], 1,
            "Follow it down to f(0), then multiply on the way back up.",
            "It is 3 × 2 × 1 × 1. The base case stops the calls."),
        ["algorithms/trees"] = Q(
            "The numbers 1, 2, 3, 4, 5 are planted in that order in a plain binary search tree. How tall is it, counted in nodes?",
            null,
            ["3", "5", "2", "1"], 1,
            "Where does each bigger number go?",
            "Every number goes to the right of the last, so the tree is a chain. A search in it is as slow as in a list."),
        ["algorithms/heaps"] = Q(
            "What does this print?",
            """
                import heapq
                h = [5, 2, 8, 1]
                heapq.heapify(h)
                print(heapq.heappop(h), heapq.heappop(h))
                """,
            ["5 2", "8 5", "1 2", "1 5"], 2,
            "heapq gives the smallest first.",
            "Each heappop removes the smallest item that is left: first 1, then 2."),
        ["algorithms/graph-search"] = Q(
            "Which search finds a path with the fewest steps in a maze where every step costs the same?",
            null,
            ["Depth-first search", "Breadth-first search", "Binary search", "Merge sort"], 1,
            "One of them finishes everything one step away before it looks two steps away.",
            "Breadth-first search visits squares in order of distance, so the first time it reaches the exit is along a shortest path."),
        ["algorithms/shortest-paths"] = Q(
            "When can Dijkstra's algorithm give a wrong answer?",
            null,
            ["When the graph has cycles", "When some edges have a negative cost", "When all edges cost 1", "When roads are one-way"], 1,
            "It trusts that a finished village can't get cheaper later.",
            "A negative edge can make a longer route cheaper after a village has been finished. Bellman-Ford handles negative costs."),
        ["algorithms/greedy-and-dynamic-programming"] = Q(
            "Coins are 1, 3 and 4. What is the fewest that make 6?",
            null,
            ["3", "2", "6", "1"], 1,
            "Greedy takes the 4 first. Is that the best start?",
            "3 + 3 uses two coins. Greedy takes 4 + 1 + 1, which is three, so it is not always right."),
    };
}
