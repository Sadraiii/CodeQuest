## Merging

`git merge feature` brings the work of `feature` into the branch you are on.

If your branch has no new commits of its own, Git just moves it forward. That is a **fast-forward**. If both branches have new commits, Git makes a **merge commit** with two parents.

?> `main` has not moved since you made `feature`. What does merging do by default?
+ Fast-forwards main to feature's newest commit
- Always creates a merge commit
- Fails with a conflict
hint: There is nothing to combine.
why: Git can simply move the `main` label forward.

## Conflicts

A **conflict** happens when both sides changed the same lines differently. Git stops and marks the file:

```text
<<<<<<< HEAD
hey
=======
hi
>>>>>>> a
```

The top part is your current branch. The bottom part comes from the branch being merged.

?> In the file above, which text is on the branch you are on?
+ hey
- hi
- Both lines
hint: Look under the `HEAD` marker.
why: HEAD is where you are, so the lines between `<<<<<<< HEAD` and `=======` are yours.

## Solving one

Edit the file so it says what it should, and delete all three markers. Then:

```text
git add notes.txt
git commit
```

To give up and go back to before the merge, run `git merge --abort`.

?> You have fixed a conflicted file. What tells Git it is solved?
- git merge --abort
+ git add on the file, then commit
- Deleting the branch
hint: You stage the version you want.
why: Staging the file marks the conflict resolved, and the commit finishes the merge.
