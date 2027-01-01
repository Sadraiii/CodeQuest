## A movable label

A **branch** is a name that points to a commit. When you commit, the branch moves to the new commit. Git calls the commit you are on **HEAD**.

```text
main
 |
 A <- B <- C
           |
        feature (HEAD)
```

Making a branch is cheap: Git only writes a new name.

?> What is a Git branch?
- A full copy of the folder
+ A name that points to a commit
- A list of changed files
hint: It is very cheap to make one.
why: A branch is a pointer. It moves forward as you commit on it.

## Switching

```text
git switch -c login-page
git switch main
```

`git switch -c` creates a branch and moves to it. Without `-c` it moves to an existing one, and your files change to match. Older guides use `git checkout` for the same jobs.

?> What does `git switch -c login-page` do?
+ Creates the branch and switches to it
- Deletes the branch
- Merges it into main
hint: `-c` stands for create.
why: `-c` makes a new branch at the current commit and moves HEAD to it.

## Why branch

Work on a branch stays apart from `main` until you merge it. `main` keeps working while you try things, and a bad idea can simply be deleted with `git branch -d name` (or `-D` if it was never merged).

?> You commit on `feature`. What happens to `main`?
- It gets the commit too
+ Nothing until you merge
- It is deleted
hint: Only the branch you are on moves.
why: The commit moves `feature` forward. `main` still points where it did.
