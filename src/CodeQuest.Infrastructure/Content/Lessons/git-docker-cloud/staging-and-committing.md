## Three places

A change moves through three places:

- the **working tree**: the files you edit
- the **staging area**: what goes into the next commit
- the **repository**: the commits

```text
git add notes.txt
git commit -m "Add notes"
```

`add` copies the change to the staging area. `commit` saves what is staged.

?> You have edited `notes.txt`. Put the commands in order to check it, stage it and commit it.
```order
git status
git add notes.txt
git commit -m "Add notes"
git log --oneline
```
hint: A change has to be staged before it can be committed, and the log shows it only afterwards.
why: Look first, stage the file, commit what is staged, and then the history shows the new commit.

## Reading status and diff

```text
git status --short
?? new.txt
 M notes.txt
A  plan.txt
```

`??` means Git isn't tracking the file, `M` means modified and `A` means added to the staging area. `git diff` shows changes that are not staged yet, and `git diff --staged` shows what will be committed.

?> Which command shows what is about to be committed?
- git diff
+ git diff --staged
- git log
hint: You want the staged changes.
why: Plain `git diff` compares the working tree with the staging area, so it leaves out staged changes.

## Ignoring files

A `.gitignore` file lists what Git should leave alone, such as build output and files with passwords.

```text
bin/
*.log
.env
```

It has no effect on a file Git already tracks. A secret that was committed stays in the history, so change the password.

?> You committed a password, then added the file to `.gitignore`. Is the password safe?
+ No, it is still in the history
- Yes, ignored files are removed
- Yes, after the next commit
hint: Old commits don't change.
why: `.gitignore` only stops new files from being tracked. Treat the password as leaked and replace it.
