## Snapshots

**Git** keeps the history of a project. The history lives in a **repository**, a hidden `.git` folder next to your files. `git init` creates one.

Each **commit** is a snapshot of the whole project at one moment, with a message, an author and a link to the commit before it. Git gives every commit an ID, a long hash such as `8fbca42…`.

```text
A  <--  B  <--  C
first          newest
```

?> What does one commit record?
+ A snapshot of the project, with a message and a link to its parent
- Only the last file you saved
- A copy of your whole computer
hint: Think of a photo of the project, plus a note about it.
why: A commit is a snapshot with information about who, when and why, and it points to the commit before it.

## Local first

Git is **distributed**: your copy holds the full history. You can commit, look back and compare without a network. A server such as GitHub holds another copy that people share.

Git and GitHub are not the same thing. Git is the tool. GitHub is a website that hosts Git repositories and adds pull requests and issues.

?> You are on a train with no internet. Can you commit?
+ Yes, the repository is on your own machine
- No, commits are stored on GitHub
- Only if you committed earlier that day
hint: Where does the `.git` folder live?
why: Committing writes to your local repository. Only sharing needs a network.

## Looking back

```text
git log --oneline
```

This lists commits, newest first, one per line. `git show <id>` shows what one commit changed.

?> Which command lists the history, one commit per line?
- git status
+ git log --oneline
- git init
hint: The history is called the log.
why: `git log` shows commits, and `--oneline` shortens each to one line.
