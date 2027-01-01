using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> GitDockerCloud() => new()
    {
        ["git-docker-cloud/what-git-remembers"] = Q(
            "You commit three times. What can you get back later?",
            null,
            ["Only the newest version", "The project as it was at any of the three commits", "Only the files you changed last", "Nothing without a server"], 1,
            "Each commit is a snapshot.",
            "Every commit records the project at that moment, and the history stays in your repository."),
        ["git-docker-cloud/staging-and-committing"] = Q(
            "What does git status --short show for a new file Git isn't tracking?",
            null,
            ["??", "M", "A", "OK"], 0,
            "Git doesn't know the file yet.",
            "?? marks an untracked file. M means modified, and A means added to the staging area."),
        ["git-docker-cloud/branches"] = Q(
            "You are on main and run git switch -c fix, then commit. Which branch moved?",
            null,
            ["main", "fix", "Both", "Neither"], 1,
            "HEAD moved to the new branch before you committed.",
            "The commit goes to the branch you are on, which is fix. main stays where it was."),
        ["git-docker-cloud/merging-and-conflicts"] = Q(
            "When does a merge conflict happen?",
            null,
            ["Whenever two branches have new commits", "When both sides changed the same lines differently", "When a branch has no commits", "When you are offline"], 1,
            "Git can combine many changes by itself.",
            "Git merges changes in different places on its own. It needs you when the same lines were changed in different ways."),
        ["git-docker-cloud/remotes-and-pull-requests"] = Q(
            "Which command sends your new commits to the remote?",
            null,
            ["git fetch", "git commit", "git push", "git clone"], 2,
            "You push work away from you.",
            "push uploads your commits. commit only saves them on your own machine."),
        ["git-docker-cloud/undoing-changes"] = Q(
            "What does git revert do?",
            null,
            ["Deletes the old commit", "Makes a new commit that undoes an old one", "Removes the repository", "Throws away your uncommitted edits"], 1,
            "It is safe on shared branches, so what can't it do to history?",
            "revert adds a commit with the opposite changes and leaves the history in place."),
        ["git-docker-cloud/containers-and-images"] = Q(
            "What is an image?",
            null,
            ["A running process", "A read-only package that containers are started from", "A screenshot of a server", "A virtual disk you log in to"], 1,
            "A container is made from it.",
            "An image holds the files and the command to run. Starting it gives a container."),
        ["git-docker-cloud/dockerfiles"] = Q(
            "Why copy the dependency list and install before copying the rest of the code?",
            null,
            ["So code changes don't reinstall every package", "Because Docker can't copy code first", "To make the program run faster", "To hide the code"], 0,
            "Think about the build cache.",
            "Steps are reused until something they depend on changes, so the slow install stays cached while you edit code."),
        ["git-docker-cloud/ports-and-volumes"] = Q(
            "What does docker run -p 8080:80 do?",
            null,
            ["Runs 80 containers", "Forwards port 8080 on the host to port 80 in the container", "Limits memory", "Forwards port 80 on the host to 8080 in the container"], 1,
            "The order is host, then container.",
            "The first number is on your computer and the second inside the container."),
        ["git-docker-cloud/docker-compose"] = Q(
            "Which command starts all the services in compose.yaml in the background?",
            null,
            ["docker compose up -d", "docker compose down", "docker build", "docker compose logs"], 0,
            "Up, and detached.",
            "up creates and starts the services, and -d detaches so your terminal is free."),
        ["git-docker-cloud/cloud-service-models"] = Q(
            "You upload your code and the provider runs it and patches the operating system. Which model is this?",
            null,
            ["IaaS", "PaaS", "SaaS", "On-premises"], 1,
            "You bring code, not a machine and not finished software.",
            "That is platform as a service: you look after your application and data, the provider the platform."),
        ["git-docker-cloud/continuous-delivery"] = Q(
            "What is the main point of continuous integration?",
            null,
            ["Testing every change automatically, soon after it is made", "Releasing once a year", "Writing code without tests", "Keeping passwords in the repository"], 0,
            "Small mistakes are cheap to fix.",
            "CI builds and tests each change, so problems show up while the change is still small."),
        ["git-docker-cloud/running-in-production"] = Q(
            "A script only needs to read one storage folder. What access should it get?",
            null,
            ["Administrator of everything", "Read access to that folder", "The owner's password", "Write access to all storage"], 1,
            "Least privilege.",
            "Give exactly what the job needs. If the script leaks, little else is exposed."),
    };
}
