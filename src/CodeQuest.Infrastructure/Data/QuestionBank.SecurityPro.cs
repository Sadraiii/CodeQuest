using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> SecurityPro() => new()
    {
        ["cybersecurity/hardening-and-privilege"] = Q(
            "A user on a Linux lab machine belongs to the group staff and may run one script as root through sudo. Why can this user get full root access?",
            """
            $ sudo -l
                (root) NOPASSWD: /opt/backup.sh
            $ ls -l /opt/backup.sh
            -rwxrwxr-x 1 root staff 310 /opt/backup.sh
            """,
            ["The group staff can change the script, and root runs whatever is in it", "NOPASSWD gives every sudo command root's password", "Shell scripts ignore file permissions when started with sudo", "Root owns the script, so anyone who runs it becomes its owner"], 0,
            "Read the middle three permission letters and ask who they apply to.",
            "The group has write access. The user can put any command in the script and run it with sudo. Only root should be able to change it."),
        ["cybersecurity/identity-and-networks"] = Q(
            "A Windows domain log shows one address with one failed sign-in each for 40 different accounts within two minutes. What does this pattern most likely show?",
            null,
            ["Password spraying: a common password tried against many accounts", "Brute force aimed at a single account", "Kerberoasting of a service account", "One user who has forgotten a password"], 0,
            "Compare the number of accounts with the number of attempts on each.",
            "Spraying tries few passwords on many accounts, so no single account reaches the lockout limit. Look for a successful sign-in from the same address."),
        ["cybersecurity/authorized-assessment"] = Q(
            "Your written scope lists 10.20.30.0/28. During testing you find that a server in scope also talks to 10.20.30.40. What do you do?",
            null,
            ["Leave that address untouched, note it, and ask for the scope to be extended in writing if needed", "Scan it gently, since it is connected to a server in scope", "Test it and state in the report that it was outside the scope", "Ask a developer in chat and test it if they say yes"], 0,
            "Work out which addresses a /28 starting at .0 contains.",
            "A /28 at .0 covers .0 to .15, so .40 is out of scope. Only a written change from someone with authority adds it."),
    };
}
