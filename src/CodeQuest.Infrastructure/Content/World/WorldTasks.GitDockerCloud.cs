using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> GitDockerCloud() =>
    [
        Quest("both-changed", "Both changed it", CodeLanguage.Python, "git-docker-cloud", Difficulty.Intermediate,
            """
            Two people took a copy of the same list and both wrote in it. Put their copies together again.

            Each input line is `name before mine theirs`: the value of one setting before anybody touched it, in my copy, and in theirs. `-` means that the setting isn't there.

            - If both copies have the same value, that is the result.
            - If only one of them changed it, the change wins.
            - If both changed it, and not to the same, it is a conflict that a person has to settle.

            Print one line per setting, in the same order: `name value`, or `name <mine|theirs>` with both values for a conflict. A setting whose result is `-` is gone, so don't print it. At the end print `conflicts N`.

            ```text
            colour red red blue
            size 10 12 14
            crew 3 4 4
            flag yes - yes
            ```

            ```text
            colour blue
            size <12|14>
            crew 4
            conflicts 1
            ```
            """,
            """
            import sys

            conflicts = 0
            for line in sys.stdin:
                name, before, mine, theirs = line.split()
                # Somebody's change is lost here
                print(name, mine)

            print(f"conflicts {conflicts}")
            """,
            """
            import sys

            conflicts = 0
            for line in sys.stdin:
                name, before, mine, theirs = line.split()
                if mine == theirs or theirs == before:
                    result = mine
                elif mine == before:
                    result = theirs
                else:
                    result = f"<{mine}|{theirs}>"
                    conflicts += 1
                if result != "-":
                    print(name, result)

            print(f"conflicts {conflicts}")
            """,
            [
                "If their value is the same as before, they didn't change it. Whose value do you use then?",
                "Check in this order: are the two copies equal, did only I change it, did only they change it? What is left is a conflict. Removing a setting is a change too.",
            ],
            [
                new("colour red red blue\nsize 10 12 14\ncrew 3 4 4\nflag yes - yes\n", "colour blue\nsize <12|14>\ncrew 4\nconflicts 1"),
                new("rope 5 5 5\nsail - new -\n", "rope 5\nsail new\nconflicts 0"),
                new("a 1 - 2\nb 1 2 -\nc 1 - -\n", "a <-|2>\nb <2|->\nconflicts 2", Hidden: true),
                new("lamp - on off\nbell - on on\nmast 2 2 -\n", "lamp <on|off>\nbell on\nconflicts 1", Hidden: true),
                new("x 1 1 1\n", "x 1\nconflicts 0", Hidden: true),
            ]),

        Quest("start-from-where", "From the top?", CodeLanguage.Python, "git-docker-cloud", Difficulty.Intermediate,
            """
            Building an image took four minutes, and all you did was fix a comma. Find out which steps have to run again.

            An image is built one step at a time, and a finished step is reused as long as nothing it uses has changed. But once one step has to run again, so does every step after it.

            The first input line holds the files that changed, separated by spaces. It may be empty. Every other line is a step, in order: `seconds name`, followed by what it uses. That is any number of these, separated by spaces:

            - a file, such as `package.json`, which means exactly that path
            - a folder, which ends in `/`. `src/` means every file whose path starts with `src/`.
            - `.`, which means every file

            Print `reused N`, the number of steps that are reused, and then `wait S`, the total number of seconds for the steps that run again.

            ```text
            src/app.js
            5 base
            40 install package.json
            3 copy src/ public/
            60 build
            ```

            ```text
            reused 2
            wait 63
            ```
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            changed = first.split()

            reused = 0
            wait = 0
            for line in lines:
                seconds, name, *uses = line.split()
                # Does this step have to run again?
                wait += int(seconds)

            print(f"reused {reused}")
            print(f"wait {wait}")
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            changed = first.split()


            def touches(use, file):
                return use == "." or use == file or (use.endswith("/") and file.startswith(use))


            reused = 0
            wait = 0
            again = False
            for line in lines:
                seconds, name, *uses = line.split()
                if any(touches(use, file) for use in uses for file in changed):
                    again = True
                if again:
                    wait += int(seconds)
                else:
                    reused += 1

            print(f"reused {reused}")
            print(f"wait {wait}")
            """,
            [
                "Once the answer is yes for one step, it is yes for the rest. What can remember that from one round of the loop to the next?",
                "Write a small function that says whether one thing a step uses covers one changed file. Set `again = True` when it does for any of them, and never set it back.",
            ],
            [
                new("src/app.js\n5 base\n40 install package.json\n3 copy src/ public/\n60 build\n", "reused 2\nwait 63"),
                new("\n5 base\n7 copy .\n", "reused 2\nwait 0"),
                new("README.md\n5 base\n2 copy .\n40 install package.json\n60 build\n", "reused 1\nwait 102", Hidden: true),
                new("src2/app.js srcs\n5 base\n3 copy src/ src\n60 build\n", "reused 3\nwait 0", Hidden: true),
                new("package.json src/a/b.js\n5 base\n3 copy src/a/\n40 install package.json\n", "reused 1\nwait 43", Hidden: true),
            ]),

        Quest("which-version", "Latest what?", CodeLanguage.Python, "git-docker-cloud", Difficulty.Intermediate,
            """
            The crate says `latest`. It doesn't say latest what, and it was written in spring.

            The input is a list of tags, one per line, in no special order. A release is a tag that is exactly a `v` and three whole numbers with dots between them, such as `v1.10.0`. No number starts with an extra 0. Everything else is not a release: `latest`, `v2.0.0-rc.1`, `1.4.2`, `v3.1`.

            Versions are compared by their first number, then by the second, then by the third. Each part is a number, so `v1.10.0` is newer than `v1.9.3`.

            Print the newest release. On the next line print `skipped N`, where N is the number of tags that aren't releases. If there is no release at all, print `no release` instead of the tag.

            ```text
            v1.9.3
            latest
            v1.10.0
            v2.0.0-rc.1
            ```

            ```text
            v1.10.0
            skipped 2
            ```
            """,
            """
            import sys

            tags = sys.stdin.read().split()

            # Which of them are releases, and which one is the newest?
            print(max(tags))
            print("skipped 0")
            """,
            """
            import re
            import sys

            tags = sys.stdin.read().split()

            releases = [tag for tag in tags if re.fullmatch(r"v[0-9]+\.[0-9]+\.[0-9]+", tag)]


            def version(tag):
                return [int(part) for part in tag[1:].split(".")]


            print(max(releases, key=version) if releases else "no release")
            print(f"skipped {len(tags) - len(releases)}")
            """,
            [
                "As text, `v1.9.3` comes after `v1.10.0`, because `9` comes after `1`. What should you compare instead?",
                "Turn `v1.10.0` into the list `[1, 10, 0]`. Python compares two lists one item at a time, so `max(releases, key=...)` does the rest.",
            ],
            [
                new("v1.9.3\nlatest\nv1.10.0\nv2.0.0-rc.1\n", "v1.10.0\nskipped 2"),
                new("latest\nfriday\n", "no release\nskipped 2"),
                new("v0.9.12\nv0.10.2\nv0.10.11\nv0.2.99\n", "v0.10.11\nskipped 0", Hidden: true),
                new("v3.1\nv3.1.0.4\n1.4.2\nvv9.9.9\nv1.0.0\nv9.x.1\n", "v1.0.0\nskipped 5", Hidden: true),
                new("v10.0.0\nv9.99.99\nv2.100.0\n", "v10.0.0\nskipped 0", Hidden: true),
            ]),

        Secret("Where they parted", CodeLanguage.Python, "git-docker-cloud",
            """
            Two branches have been lying in here so long that nobody remembers where they parted. The commits do.

            Every commit knows its parents: usually one, two or more after a merge, and none for the very first. A branch is a name that points to its newest commit, and its history is that commit, its parents, their parents and so on, all the way back.

            The input comes in one of two forms:

            - The first line is `list ours theirs`, the newest commits of the two branches. Every other line is a commit followed by its parents, in no special order.
            - The only line is `gen n`, a history of `n` commits (at least 10). The given code builds it.

            Find the commits that are in both histories. Of those, leave out every commit that is in the history of another one that both have. What is left is where the branches parted. It is usually one commit, but there can be more.

            Print the names of those commits in alphabetical order, separated by spaces, or `never met` if the histories share nothing. On the next line print `ours A, theirs B`: how many commits are only in our history, and how many are only in theirs.

            ```text
            list e d
            a
            b a
            c b
            d b
            e c
            ```

            ```text
            b
            ours 2, theirs 1
            ```
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            kind, *rest = first.split()
            parents = {}
            if kind == "list":
                ours, theirs = rest
                for line in lines:
                    commit, *before = line.split()
                    parents[commit] = before
            else:
                n = int(rest[0])
                for i in range(n):
                    parents[f"c{i}"] = [f"c{i - step}" for step in ((2, 5) if i % 5 == 0 else (2,)) if i >= step]
                ours, theirs = f"c{n - 1}", f"c{n - 2}"

            # Find both histories, and where they parted

            print("never met")
            print("ours 0, theirs 0")
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            kind, *rest = first.split()
            parents = {}
            if kind == "list":
                ours, theirs = rest
                for line in lines:
                    commit, *before = line.split()
                    parents[commit] = before
            else:
                n = int(rest[0])
                for i in range(n):
                    parents[f"c{i}"] = [f"c{i - step}" for step in ((2, 5) if i % 5 == 0 else (2,)) if i >= step]
                ours, theirs = f"c{n - 1}", f"c{n - 2}"


            def history(newest):
                seen = {newest}
                waiting = [newest]
                while waiting:
                    for parent in parents[waiting.pop()]:
                        if parent not in seen:
                            seen.add(parent)
                            waiting.append(parent)
                return seen


            mine, yours = history(ours), history(theirs)
            both = mine & yours
            older = {parent for commit in both for parent in parents[commit]}

            print(" ".join(sorted(both - older)) or "never met")
            print(f"ours {len(mine - yours)}, theirs {len(yours - mine)}")
            """,
            [
                "A history can be very long. What can you use instead of a function that calls itself once per commit?",
                "Keep a list of commits to visit and a set of those you have seen. With the two histories as sets, `&` and `-` answer most of the question.",
                "If both have a commit, both have its parents too. So a shared commit is in the history of another shared one exactly when it is the parent of some shared commit.",
            ],
            [
                new("list e d\na\nb a\nc b\nd b\ne c\n", "b\nours 2, theirs 1"),
                new("list b a\nb a\na\n", "a\nours 1, theirs 0"),
                new("list x y\nx\ny\n", "never met\nours 1, theirs 1", Hidden: true),
                new("list m n\nr\na r\nb r\nm a b\nn b a\n", "a b\nours 1, theirs 1", Hidden: true),
                new("list f g\nroot\nk root\np k\nq root\nf p q\ng k\n", "k\nours 3, theirs 1", Hidden: true),
                new("gen 100000\n", "c99990\nours 7, theirs 4", Hidden: true),
            ]),
    ];
}
