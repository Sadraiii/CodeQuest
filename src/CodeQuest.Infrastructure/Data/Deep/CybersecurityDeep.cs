using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data.Deep;

/// <summary>The Lower Cellars: the deeper cybersecurity lessons and their trial questions.</summary>
internal static class CybersecurityDeep
{
    public static IReadOnlyList<DeepLesson> Lessons =>
    [
        new("hashes-and-signatures", "Hashes & Signatures", "Tell whether data was changed, and who could have made it.", Difficulty.Intermediate,
            QuestionBank.Q(
                "A webhook is checked like this. What is wrong?",
                """
                expected = hashlib.sha256(body).hexdigest()
                if hmac.compare_digest(request_tag, expected):
                    accept(body)
                """,
                ["Anyone can compute the tag, because no secret is used", "compare_digest cannot compare strings", "SHA-256 gives a different result every time", "The body must be compared with =="], 0,
                "What does the sender need to know to make a matching tag?",
                "A plain SHA-256 has no key. Use HMAC with a shared secret, so only a holder of the secret can make the tag.")),

        new("files-from-strangers", "Files From Strangers", "Path traversal and uploads: names and content are input.", Difficulty.Intermediate,
            QuestionBank.Q(
                "What does this print?",
                """
                import posixpath
                base = "/srv/files"
                name = "../files-old/a.txt"
                path = posixpath.normpath(posixpath.join(base, name))
                print(path.startswith(base))
                """,
                ["True", "False", "A ValueError", "None"], 0,
                "Work out the tidied path, then compare it letter by letter.",
                "The path is /srv/files-old/a.txt. It is another folder, but its text starts with /srv/files. Compare with base + \"/\".")),

        new("server-side-request-forgery", "Server-Side Request Forgery", "Stop your server from fetching addresses it never should.", Difficulty.Advanced,
            QuestionBank.Q(
                "A fetcher checks that the URL's host resolves to a public address, then follows redirects. What can still happen?",
                null,
                ["A redirect sends it to an internal address that was never checked", "Public addresses cannot redirect", "Only the first byte is downloaded", "Nothing, the check covers every request"], 0,
                "Which requests did the check look at?",
                "Each redirect is a new URL. Check every one, or do not follow them.")),

        new("secrets-and-dependencies", "Secrets & Dependencies", "Keep keys out of code, and know what you install.", Difficulty.Intermediate,
            QuestionBank.Q(
                "A key was committed last week and removed in the next commit. Is it safe now?",
                null,
                ["No, it is still in the history and should be revoked", "Yes, the newest version no longer has it", "Yes, if the repository is private", "Yes, after one week keys expire"], 0,
                "Can someone still look at the earlier commit?",
                "Git keeps old versions. Revoke the key, then clean up and check whether it was used.")),

        new("incident-response", "Incident Response", "Prepare, build a timeline, contain, recover and learn.", Difficulty.Advanced,
            QuestionBank.Q(
                "You find that an intruder is logged in with a stolen account. What is the best first step?",
                null,
                ["Disable the account, end its sessions and keep the logs", "Delete the logs so the intruder cannot read them", "Change the password next week", "Write the report before touching anything"], 0,
                "Stop the damage without destroying the evidence.",
                "Containment limits the harm, and the logs are needed to learn what happened.")),
    ];
}
