namespace CodeQuest.Core.World;

public static partial class WorldMap
{
    /// <summary>
    /// The six finds of a region are always found the same way, in this order: 3 lessons cleared, the first code task
    /// passed, the region cleared, its boss beaten, a side quest done, and the secret task or the second boss.
    /// In a theory region every code task is a side quest, so the second find comes after 6 lessons instead.
    /// </summary>
    public static IReadOnlyList<RegionExtras> All { get; } =
    [
        new("python", "Del", "Del's yard",
            "I'm Del. When no name points to a thing anymore, I take it away. You'd be surprised what people drop.",
            [
                new("one-egg", "Three programs forgot the same comma. Find it.", 7),
                new("two-names", "Somebody changed the copy, and the original changed too.", 8),
                new("left-open", "Close four files, also when the program crashes halfway.", 15),
            ],
            "Somebody wrote TODO on the planks and never came back. The function in here has tests, but no name and no code.",
            ["tmp", "x2", "foo", "asdf"], ["def ?():", "..."],
            [
                new("egg", "Egg", "How Python packages used to be shipped."),
                new("comma", "Lost comma", "Turns (\"egg\") into a tuple."),
                new("skin", "Shed skin", "Python 2. It outgrew it."),
                new("wheel", "Wheel", "How Python packages are shipped now. Somebody did reinvent it."),
                new("pickle", "Pickle", "An object in a jar. Don't open one from a stranger."),
                new("tusk", "Walrus tusk", ":= is called the walrus. This is all it left."),
            ],
            "the-default-toad"),

        new("csharp", "Linq", "Linq's lookout",
            "I'm Linq. You can ask me for everything over 50 right now. I'll look when you need the answer.",
            [
                new("ask-later", "The query was written before the list was full. Which answer does it give?", 7),
                new("first-or-nothing", "First() crashes on an empty list. Nobody told it the list was empty.", 8),
                new("group-photo", "Put everybody in the right row, and count heads.", 9),
            ],
            "A sequence has been running in here since the last release. It doesn't end, and nobody wrote that down.",
            ["obj", "tmp2", "str", "Foo"], ["while(1)", "i++"],
            [
                new("semicolon", "Semicolon", "The program did nothing without it, and it is this small."),
                new("parachute", "Parachute", "?. has saved more programs than any of them will admit."),
                new("boxed", "Boxed 42", "It was a number before it became an object."),
                new("sealed", "Sealed letter", "A sealed class. Nobody inherits it."),
                new("fork", "Tuning fork", "It only plays one note: C sharp."),
                new("spool", "One thread", "Somebody has been waiting at the other end of it since startup."),
            ],
            "the-deadlock"),

        new("blazor", "Bind", "Bind's perch",
            "I'm Bind. Type something and I say it. Say something and you've typed it. It saves a lot of arguing.",
            [
                new("say-it-back", "You type, I repeat. Two-way binding without the browser.", 3),
                new("who-moved", "One item moved, and the whole list was drawn again. Use the keys.", 9),
                new("say-it-once", "Three buttons, and they all say the last name.", 10),
            ],
            "A component sits in here and renders all day. Nobody asked it to, and nobody has looked at it since.",
            ["div2", "btn", "x", "a1"], ["Render()", "..."],
            [
                new("at", "Branding iron", "Everything @ touches becomes C#."),
                new("puzzle", "Puzzle piece", "ChildContent. It fits wherever somebody left room for it."),
                new("mirror", "Mirror", "@bind. You change, it changes. It changes, you change."),
                new("key", "Key", "@key. Without it the list forgets who is who."),
                new("coal", "Hot coal", "Hot reload. Still warm from the last save."),
                new("plug", "Plug", "The live connection. Please don't step on it."),
            ],
            "the-leaky-boiler"),

        new("rest-apis", "Patch", "Patch's post office",
            "I'm Patch. Write down the one thing you want changed, and I'll leave the rest alone.",
            [
                new("only-the-collar", "A PATCH changes the fields it was sent. The rest stay.", 3),
                new("page-two", "Ten letters at a time, and say where the next ten are.", 7),
                new("same-letter-twice", "The client tried again. Give the same answer, not a second parcel.", 9),
            ],
            "Every client that was ever turned away is queueing in here. They all try again at the same moment.",
            ["v2", "v2b", "old", "new"], ["GET 429", "429"],
            [
                new("signpost", "Signpost", "404. It used to point at something."),
                new("stamp", "Stamp", "POST. Every time you use it, something new exists."),
                new("cookie", "Cookie", "You got it once, and now you have to show it every time."),
                new("teapot", "Teapot", "418. It was asked for coffee."),
                new("token", "Bearer token", "Whoever holds it is you."),
                new("bell", "Bell", "A webhook. Don't call us."),
            ],
            "the-unpaged-centipede"),

        new("cybersecurity", "Salt", "Salt's hedge",
            "I'm Salt. Two people with the same password shouldn't look the same, so each of them gets a pinch.",
            [
                new("pinch-of-salt", "Two people chose the same password. Nobody should be able to see that.", 6),
                new("who-knocked", "Somebody tried forty passwords in a minute. Find the address in the log.", 7),
                new("stay-inside", "The file name says ../../etc. Keep everyone in the folder.", 9),
            ],
            "There is a note in here that says you are the admin. It is signed. Check the signature first.",
            ["pw", "pw1", "key", "1234"], ["sig: ?", "no"],
            [
                new("sticky", "Sticky note", "It was under the keyboard. It is always under the keyboard."),
                new("hook", "Hook", "It came with an e-mail from the boss."),
                new("moustache", "False moustache", "A forged identity. Three people have already let it in."),
                new("worm", "Worm", "It opened one attachment. Now it lives in all the jars."),
                new("sandbox", "Sandbox", "Strange programs may play here. They may not leave."),
                new("honeypot", "Honeypot", "Left out on purpose. Whoever takes some gets written down."),
            ],
            "the-injection-mosquito"),

        new("machine-learning", "Epoch", "Epoch's track",
            "I'm Epoch. Same lap every time, and a little less wrong after each one. No, I don't know how many are left.",
            [
                new("one-lap", "Take one step downhill. Then another one.", 5),
                new("keep-some", "Peek at the test data, and the score is a lie.", 6),
                new("stop-in-time", "The score on new data has stopped getting better. So should you.", 9),
            ],
            "Someone left a dataset in here with no labels on half of it. The neighbours might know.",
            ["df", "df2", "X_2", "y_"], ["k = ?", "5:1"],
            [
                new("cat", "Cat photo", "The training data. 96 percent cat, 4 percent croissant."),
                new("seeds", "Seeds", "Random seed 42. Same packet, same flowers, every time."),
                new("marble", "Marble", "It rolled downhill until it stopped. There is a deeper bowl right next to this one."),
                new("weight", "Weight", "One of 7,000,000,000. Nobody knows what it does, but don't remove it."),
                new("bulb", "Light bulb", "Dropout. Half the time it is off, and it learns better that way."),
                new("cone", "Pine cone", "From a random forest. A hundred trees voted on where it should fall."),
            ],
            "the-peeking-octopus"),

        new("algorithms", "Mid", "Mid's mound",
            "I'm Mid. I start digging in the middle and throw half of it away. I have never needed a second shovel.",
            [
                new("left-or-right", "Find the place in thirty looks, not a billion.", 3),
                new("both-ends", "One sorted list, two fingers, one sum.", 6),
                new("write-it-down", "The rabbits ask the same question again and again.", 9),
            ],
            "A long row of tools hangs in here. Somebody started over from the first hook every time.",
            ["i", "j", "ii", "k2"], ["best = ?", "i=0"],
            [
                new("plates", "Plates", "A stack. The one you want is at the bottom."),
                new("ticket", "Queue ticket", "First in, first out. Number 1 was served in 1970."),
                new("bubble", "Bubble", "From a bubble sort. It is still on its way up."),
                new("doll", "Nesting doll", "Recursion. The smallest one is the base case, and somebody has lost it."),
                new("tree", "Potted tree", "A binary tree, the way programmers draw them: root at the top."),
                new("hourglass", "Hourglass", "O(2ⁿ). You can turn it over as often as you like."),
            ],
            "the-fibonacci-rabbits"),

        new("networking", "Ping", "Ping's cable",
            "I'm Ping. I shout, and then I count until somebody answers. It's rude, but it's the only way to know who is home.",
            [
                new("anybody-there", "Shout four times, and count what comes back.", 3),
                new("round-and-round", "Two routers send the same packet back and forth. It has to end somewhere.", 6),
                new("yesterdays-page", "The answer was right when it was written down. How long is it good for?", 11),
            ],
            "Every switch in here is blinking. Somebody plugged in one cable extra, and now they are all telling each other the same thing.",
            ["eth7", "usb?", "red2", "old"], ["who has", "?"],
            [
                new("can", "Tin can", "Layer 1. The string is the whole network."),
                new("bottle", "Message in a bottle", "UDP. It was sent. That is all anybody can promise."),
                new("glove", "Glove", "SYN, SYN-ACK, ACK. It shakes hands before it says anything."),
                new("candle", "Short candle", "TTL. It burns one notch at every router, and then it is dark."),
                new("phonebook", "Phone book", "DNS. Everybody looks you up in it, and half the pages are yesterday's."),
                new("doorplate", "Door number 443", "HTTPS. The same house as number 80, but this door has a lock."),
            ],
            "the-broadcast-storm"),

        new("git-docker-cloud", "Stash", "Stash's storeroom",
            "I'm Stash. I put things away before anybody asks whether they are finished. Don't ask how much there is in here.",
            [
                new("both-changed", "Two copies of the same list, and both have been written in.", 4),
                new("start-from-where", "You fixed a comma, and the image took four minutes to build. Why?", 8),
                new("which-version", "The crate says latest. Find out latest what.", 12),
            ],
            "Two branches have grown in through the wall. They were the same tree once, but there is no sign to say where.",
            ["fix", "fix2", "final", "WIP"], ["<<<<<<<", "??"],
            [
                new("cherry", "Cherries", "A cherry-pick. One commit, from somebody else's tree."),
                new("blame", "Pointing hand", "git blame. It points at whoever touched the line last. Often that's you."),
                new("sock", "One sock", "git stash. It was put away for a minute, in March."),
                new("shipbottle", "Ship in a bottle", "A container. It runs on everybody's machine, and nobody knows how it got in."),
                new("cloudjar", "Jar of cloud", "The cloud. It is somebody else's computer."),
                new("tag", "Luggage tag", "latest. It doesn't say latest what."),
            ],
            "the-force-push-ram"),

        new("architecture", "Seam", "Seam's workshop",
            "I'm Seam. I build every wall with a place where you can take it apart. Ask the people who didn't.",
            [
                new("leaning-rooms", "Two rooms lean on each other. Neither can be rebuilt first.", 2),
                new("wrong-way-up", "Somebody in the cellar is calling the roof. Find out who.", 4),
                new("when-one-falls", "One service is down. Who goes with it, and who has a plan B?", 11),
            ],
            "A plan for the whole house hangs in here, with arrows between all the rooms. It has no date, no name and no beginning.",
            ["Utils", "Misc", "New2", "Base"], ["TODO:", "map"],
            [
                new("menhir", "Standing stone", "A monolith. It has been in one piece for four thousand years."),
                new("napkin", "Napkin", "The whole architecture. The coffee ring is a service now."),
                new("onion", "Onion", "Layers. The rules are in the middle, and somebody always cries."),
                new("fuse", "Fuse", "A circuit breaker. It gives up quickly, so the rest doesn't have to."),
                new("adapter", "Travel adapter", "Ports and adapters. The lamp doesn't have to know what country it is in."),
                new("wedge", "Wedge", "TEMP, it says. It was put in for a day, and now the whole floor rests on it."),
            ],
            "the-distributed-monolith"),

        new("sql", "Null", "Null's shaft",
            "I'm Null. Please don't write 0. Zero is a number, and I'm just not filled in yet.",
            [
                new("at-least-at-most", "Not every chest has been counted. Say what can be said anyway.", 5),
                new("who-walked-friday", "The list of who walked is easy. The list of who didn't is what matters.", 8),
                new("below-zero", "Some accounts are in trouble. Find the day it began.", 12),
            ],
            "The old books are kept in here. Some of them are thinner than they should be.",
            ["tmp", "tmp2", "old", "bak"], ["SELECT *", "???"],
            [
                new("number", "Cloakroom number", "A primary key. There is only one number 7, and your coat hangs on it."),
                new("colander", "Colander", "WHERE. It decides who stays and who goes down the drain."),
                new("frame", "Empty frame", "NULL. It isn't a picture of nothing. Nobody has put one in."),
                new("zipper", "Zip", "A join. It works when every tooth finds the one that belongs to it."),
                new("drawer", "Card index", "An index. Slower to put things in, and much faster to find them again."),
                new("eraser", "Eraser", "DELETE. It didn't ask which row, and nobody told it."),
            ],
            "the-whereless-moth"),
    ];
}
