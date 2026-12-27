using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> SecurityFoundations() => new()
    {
        ["cybersecurity/never-trust-the-client"] = Q(
            "Which of these can a server safely use to decide who is making a request?",
            null,
            ["The user ID stored in the server's own session", "A userId hidden field in the form", "An isManager value in the request body", "A role chosen in a disabled dropdown"], 0,
            "Which of these values did the client never get to write?",
            "The server created the session at login and keeps the user ID itself. Everything in the form or body can be changed by whoever sends the request."),
        ["cybersecurity/how-machines-talk"] = Q(
            "A server on your computer listens on 127.0.0.1:8000. Who can connect to it?",
            null,
            ["Only programs on the same computer", "Every device on the same Wi-Fi", "Anyone on the internet", "Only devices that trust its certificate"], 0,
            "What kind of address is 127.0.0.1?",
            "127.0.0.1 is the loopback address. Traffic to it never leaves the machine."),
        ["cybersecurity/linux-and-windows"] = Q(
            "Apart from root, who can read the file in this listing?",
            "-rw-r----- 1 webapp devs 512 config.env",
            ["The user webapp and members of the group devs", "Only the user webapp", "Every user on the machine", "Members of devs, but not webapp"], 0,
            "Split the permissions into owner, group and others.",
            "The owner webapp has rw-, the group devs has r--, and everyone else has ---."),
        ["cybersecurity/threat-modelling"] = Q(
            "You run a deliberately vulnerable VM for practice. Which network setup is safe for it?",
            null,
            ["A single Host-only adapter", "A Bridged adapter", "A Bridged adapter and a strong login password", "NAT with a port forwarded from your home network"], 0,
            "Which setup gives nothing outside your own computer a way in?",
            "A host-only network connects only the host and its VMs. Bridged and port forwarding let other machines reach the target, and a password does not remove its flaws."),
    };
}
