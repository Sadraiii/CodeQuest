using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> SecurityWeb2() => new()
    {
        ["cybersecurity/xss-and-csrf"] = Q(
            "A comment box is filled with this line. Which change stops stored XSS and still shows the comment exactly as typed?",
            "box.innerHTML = comment;",
            [
                "box.innerHTML = comment.replace(\"<script>\", \"\");",
                "Limit the comment field to 200 characters",
                "box.textContent = comment;",
                "Set the HttpOnly flag on the session cookie",
            ], 2,
            "Which choice stops the browser from reading the comment as HTML at all?",
            "textContent writes the value as text. A filter for one tag, a length limit and HttpOnly all leave the HTML parser running on user input."),
        ["cybersecurity/misconfiguration-and-review"] = Q(
            "A .NET project may have a vulnerability in a package it only depends on indirectly. Which command would list it?",
            null,
            [
                "dotnet package list --vulnerable --include-transitive",
                "dotnet package list --vulnerable",
                "dotnet package list --outdated",
                "dotnet build --no-restore",
            ], 0,
            "Indirect dependencies are called transitive.",
            "--vulnerable shows packages with known advisories, and --include-transitive extends the list to the packages your packages depend on."),
        ["cybersecurity/testing-method"] = Q(
            "An Nmap scan of your lab VM lists this line. Which conclusion is justified?",
            "21/tcp open  ftp  vsftpd 2.3.4",
            [
                "The server has certainly been broken into",
                "The version is a lead that still has to be verified",
                "Every FTP server is vulnerable",
                "A firewall is blocking the port",
            ], 1,
            "Separate what the scan observed from what you would still have to prove.",
            "The port is open and the service reports a version. A backdoored copy of vsftpd 2.3.4 was distributed in 2011, so check this server before you report it."),
    };
}
