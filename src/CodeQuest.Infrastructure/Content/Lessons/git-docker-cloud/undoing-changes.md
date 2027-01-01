## Not committed yet

```text
git restore --staged notes.txt
git restore notes.txt
```

The first takes a file out of the staging area and keeps your edit. The second throws the edit away and brings back the staged version. That edit is gone for good.

?> You staged a file by mistake and want to keep the edit. Which command?
+ git restore --staged notes.txt
- git restore notes.txt
- git revert notes.txt
hint: Only the staging area should change.
why: With `--staged` the working file is left as it is.

## Already committed

`git revert <id>` makes a **new** commit that undoes an old one. The history stays, so it is safe on a shared branch.

`git reset` moves the branch back to an earlier commit. With `--hard` it also throws away changes in your files.

?> A bad commit is already on the shared `main`. What is the safe fix?
+ git revert
- git reset --hard and force push
- Deleting the .git folder
hint: Don't rewrite what others have.
why: A revert adds a commit, so everyone else's history still fits.

## Amending

`git commit --amend` replaces your newest commit, for example to fix its message. It makes a new commit with a new ID, so use it only before you have shared the old one.

?> When is `--amend` safe?
- Any time
+ Before you have pushed the commit
- Only after it has been merged
hint: It replaces the commit with a different one.
why: If others already have the old commit, replacing it makes your histories disagree.
