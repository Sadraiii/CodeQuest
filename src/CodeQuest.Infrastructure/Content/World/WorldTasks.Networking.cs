using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> Networking() =>
    [
        Quest("anybody-there", "Anybody there?", CodeLanguage.Python, "networking", Difficulty.Intermediate,
            """
            Ping the bat shouts a number into the dark and waits for the echo. Work out how well that went.

            Each input line is `<time> shout <number>` or `<time> echo <number>`. Times are whole milliseconds and the lines are in time order. Every shout has its own number.

            An echo counts when it comes back at most 1000 ms after the shout with the same number. Only the first echo of a shout counts. Ignore an echo of a number nobody has shouted.

            Print three lines, as in the example: how many shouts were sent and how many came back, how many percent were lost (rounded down), and the fastest and slowest echo in ms. If nothing came back, the third line is `nobody there`. There is always at least one shout.

            ```text
            0 shout 1
            20 echo 1
            1000 shout 2
            1085 echo 2
            2000 shout 3
            3000 shout 4
            3012 echo 4
            ```

            ```text
            sent 4, back 3
            lost 25%
            fastest 12, slowest 85
            ```
            """,
            """
            import sys

            sent = 0
            waits = []
            for line in sys.stdin:
                time, kind, number = line.split()
                # Remember when each number was shouted, and measure the wait when its echo comes

            print(f"sent {sent}, back {len(waits)}")
            """,
            """
            import sys

            shouted = {}
            waits = {}
            for line in sys.stdin:
                time, kind, number = line.split()
                if kind == "shout":
                    shouted[number] = int(time)
                elif number in shouted and number not in waits:
                    wait = int(time) - shouted[number]
                    if wait <= 1000:
                        waits[number] = wait

            sent, back = len(shouted), len(waits)
            print(f"sent {sent}, back {back}")
            print(f"lost {(sent - back) * 100 // sent}%")
            if waits:
                print(f"fastest {min(waits.values())}, slowest {max(waits.values())}")
            else:
                print("nobody there")
            """,
            [
                "An echo only says its number. What must you have written down to know how long it took?",
                "Keep two dictionaries, one from number to shouting time and one from number to waiting time. Skip an echo whose number is already in the second one.",
            ],
            [
                new("0 shout 1\n20 echo 1\n1000 shout 2\n1085 echo 2\n2000 shout 3\n3000 shout 4\n3012 echo 4\n", "sent 4, back 3\nlost 25%\nfastest 12, slowest 85"),
                new("0 shout 1\n1001 echo 1\n", "sent 1, back 0\nlost 100%\nnobody there"),
                new("5 shout 7\n6 echo 8\n30 echo 7\n900 echo 7\n", "sent 1, back 1\nlost 0%\nfastest 25, slowest 25", Hidden: true),
                new("0 shout 1\n10 shout 2\n20 shout 3\n500 echo 3\n1000 echo 1\n1011 echo 2\n", "sent 3, back 2\nlost 33%\nfastest 480, slowest 1000", Hidden: true),
                new("0 shout a\n1 shout b\n2 shout c\n2 echo c\n", "sent 3, back 1\nlost 66%\nfastest 0, slowest 0", Hidden: true),
            ]),

        Quest("round-and-round", "Round and round", CodeLanguage.Python, "networking", Difficulty.Intermediate,
            """
            Two routers each think the other one knows the way. Without a limit, a packet between them would never stop. That limit is the TTL, a number that every router takes 1 off.

            The first input line is `ttl start goal`, where `ttl` is at least 1. Every other line is `router next`: where that router sends packets for the goal.

            Follow the packet from `start`. Each router it reaches does this, in this order:

            1. If the router is the goal, the packet has arrived.
            2. Take 1 off the TTL. If it is now 0, the packet is thrown away here.
            3. Send the packet to the next router. If this router has no line in the list, there is no route.

            Print the routers the packet reached, joined with ` > `. On the next line print `arrived`, `thrown away at <router>` or `no route at <router>`. If the packet reached some router more than once, print `going in circles` as a third line.

            ```text
            5 hut mast
            hut pier
            pier rock
            rock pier
            ```

            ```text
            hut > pier > rock > pier > rock
            thrown away at rock
            going in circles
            ```
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            ttl, start, goal = first.split()
            ttl = int(ttl)
            way = dict(line.split() for line in lines)

            path = [start]
            # Follow the packet, one router at a time

            print(" > ".join(path))
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            ttl, start, goal = first.split()
            ttl = int(ttl)
            way = dict(line.split() for line in lines)

            path = [start]
            while True:
                here = path[-1]
                if here == goal:
                    end = "arrived"
                    break
                ttl -= 1
                if ttl == 0:
                    end = f"thrown away at {here}"
                    break
                if here not in way:
                    end = f"no route at {here}"
                    break
                path.append(way[here])

            print(" > ".join(path))
            print(end)
            if len(set(path)) < len(path):
                print("going in circles")
            """,
            [
                "Write the three rules as three `if` statements in the same order as in the text. Which of them end the loop?",
                "The last item in `path` is where the packet is. Loop forever, `break` with a message when a rule ends the journey, and otherwise append `way[here]`.",
            ],
            [
                new("5 hut mast\nhut pier\npier rock\nrock pier\n", "hut > pier > rock > pier > rock\nthrown away at rock\ngoing in circles"),
                new("64 hut mast\nhut pier\npier mast\n", "hut > pier > mast\narrived"),
                new("1 hut hut\n", "hut\narrived", Hidden: true),
                new("2 hut mast\nhut mast\n", "hut > mast\narrived", Hidden: true),
                new("2 hut mast\nhut pier\npier mast\n", "hut > pier\nthrown away at pier", Hidden: true),
                new("9 hut mast\nhut pier\n", "hut > pier\nno route at pier", Hidden: true),
            ]),

        Quest("yesterdays-page", "Yesterday's page", CodeLanguage.Python, "networking", Difficulty.Intermediate,
            """
            Nobody asks for the same address every time. They write the answer down, and it is good for as many seconds as the DNS record's TTL says. After that it may be wrong, and they have to ask again.

            The first input line is the number of names `n`. Then come `n` lines `name ttl`. The remaining lines are lookups, `<second> <name>`, in time order.

            For each lookup, print one of these:

            - `no such name` if the name isn't in the list
            - `remembered, N left` if the answer is already written down and still good, where N is how many seconds it has left
            - `asked` if somebody has to ask. The answer is then written down, and it is good from that second.

            An answer with a TTL of 60 that was asked for at second 100 is good up to and including second 159. Looking at a written answer doesn't make it last longer.

            ```text
            2
            map.isles 60
            mail.isles 300
            100 map.isles
            159 map.isles
            160 map.isles
            161 mail.isles
            170 fish.isles
            ```

            ```text
            asked
            remembered, 1 left
            asked
            asked
            no such name
            ```
            """,
            """
            import sys

            lines = sys.stdin.read().splitlines()
            n = int(lines[0])
            ttl = {}
            for line in lines[1:n + 1]:
                name, seconds = line.split()
                ttl[name] = int(seconds)

            for line in lines[n + 1:]:
                now, name = line.split()
                now = int(now)
                # Is the answer written down, and is it still good?
                print("asked")
            """,
            """
            import sys

            lines = sys.stdin.read().splitlines()
            n = int(lines[0])
            ttl = {}
            for line in lines[1:n + 1]:
                name, seconds = line.split()
                ttl[name] = int(seconds)

            good_until = {}
            for line in lines[n + 1:]:
                now, name = line.split()
                now = int(now)
                if name not in ttl:
                    print("no such name")
                elif good_until.get(name, now) > now:
                    print(f"remembered, {good_until[name] - now} left")
                else:
                    good_until[name] = now + ttl[name]
                    print("asked")
            """,
            [
                "What is the one number you need to write down for each name, so that you can tell later whether the answer is still good?",
                "Keep a dictionary from name to the second where the answer stops being good, `now + ttl`. The answer is good while that second is greater than `now`.",
            ],
            [
                new("2\nmap.isles 60\nmail.isles 300\n100 map.isles\n159 map.isles\n160 map.isles\n161 mail.isles\n170 fish.isles\n", "asked\nremembered, 1 left\nasked\nasked\nno such name"),
                new("1\na 10\n0 a\n5 a\n9 a\n10 a\n", "asked\nremembered, 5 left\nremembered, 1 left\nasked"),
                new("1\na 0\n3 a\n3 a\n4 a\n", "asked\nasked\nasked", Hidden: true),
                new("2\na 5\nb 100\n1 a\n1 b\n6 a\n6 b\n7 a\n100 b\n101 b\n", "asked\nasked\nasked\nremembered, 95 left\nremembered, 4 left\nremembered, 1 left\nasked", Hidden: true),
                new("0\n5 a\n", "no such name", Hidden: true),
            ]),

        Secret("One cable too many", CodeLanguage.Python, "networking",
            """
            Somebody saw a loose cable and plugged it in to be helpful. Now there is a ring, and one shout to everybody goes round it forever.

            Unplug cables until there is no ring anywhere. Every pair of switches that could reach each other before must still be able to, and the cables that stay must cost as little as possible in total.

            The input describes the cables. Either the first line is `list`, and every other line is a cable `switch switch cost`. Or the only line is `gen n m`, which stands for `m` cables between `n` switches; the given code builds them. A cable may have both ends in the same switch, and there may be several cables between the same two switches.

            Print three lines:

            - `unplug U`, the number of cables you unplug
            - `cost C`, the total cost of the cables that stay
            - `groups G`, the number of groups of switches that can reach each other. Count only switches that have a cable.

            ```text
            list
            hut mast 4
            mast rock 1
            rock hut 3
            pier boat 2
            ```

            ```text
            unplug 1
            cost 6
            groups 2
            ```
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            if first == "list":
                cables = [(a, b, int(cost)) for a, b, cost in (line.split() for line in lines)]
            else:
                n, m = map(int, first.split()[1:])
                cables = [(i * 7919 % n, (i * i + 1) % n, i * 31 % 1000) for i in range(m)]

            # Decide for each cable whether it stays
            unplugged = 0
            cost = 0
            groups = 0

            print(f"unplug {unplugged}")
            print(f"cost {cost}")
            print(f"groups {groups}")
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            if first == "list":
                cables = [(a, b, int(cost)) for a, b, cost in (line.split() for line in lines)]
            else:
                n, m = map(int, first.split()[1:])
                cables = [(i * 7919 % n, (i * i + 1) % n, i * 31 % 1000) for i in range(m)]

            boss = {}
            for a, b, _ in cables:
                boss[a], boss[b] = a, b


            def leader(switch):
                while boss[switch] != switch:
                    boss[switch] = boss[boss[switch]]
                    switch = boss[switch]
                return switch


            unplugged = total = 0
            groups = len(boss)
            for a, b, cost in sorted(cables, key=lambda cable: cable[2]):
                one, other = leader(a), leader(b)
                if one == other:
                    unplugged += 1
                else:
                    boss[one] = other
                    total += cost
                    groups -= 1

            print(f"unplug {unplugged}")
            print(f"cost {total}")
            print(f"groups {groups}")
            """,
            [
                "Start with every cable unplugged and plug them in again, one at a time. In which order, if it has to be cheap?",
                "Take the cables from cheapest to dearest. A cable makes a ring exactly when its two ends are already in the same group, so leave that one out.",
                "Give each switch a `boss`, at first itself. Following the bosses to the end gives the group's leader. Joining two groups means giving one leader the other one as its boss.",
            ],
            [
                new("list\nhut mast 4\nmast rock 1\nrock hut 3\npier boat 2\n", "unplug 1\ncost 6\ngroups 2"),
                new("list\na b 5\na b 2\na a 1\n", "unplug 2\ncost 2\ngroups 1"),
                new("list\na b 1\nc d 1\nb c 9\nd a 7\na c 8\n", "unplug 2\ncost 9\ngroups 1", Hidden: true),
                new("list\n", "unplug 0\ncost 0\ngroups 0", Hidden: true),
                new("gen 60000 200000\n", "unplug 140001\ncost 29969067\ngroups 1", Hidden: true),
            ]),
    ];
}
