## Remotes

A **remote** is another copy of the repository, usually on a server. `git clone <url>` copies one to your machine and names it `origin`.

```text
git push origin login-page
git fetch origin
git pull
```

`push` sends your commits. `fetch` downloads new commits without touching your files. `pull` fetches and then integrates them into your branch. If both sides have new commits, Git may ask you how: `git pull --no-rebase` merges them.

?> Which command downloads new commits but leaves your files alone?
- git pull
+ git fetch
- git push
hint: Pull does two things. You want only the first.
why: `fetch` updates what you know about the remote. `pull` also merges or rebases.

## A rejected push

If someone else pushed first, your push is rejected because the server has commits you don't. Get them first, sort out any conflicts, then push again.

Forcing the push would throw away their commits, so don't do it on a shared branch.

?> Your push to a shared branch is rejected. What should you do?
+ Pull their commits, then push again
- Push with --force
- Delete the remote branch
hint: Their work should survive.
why: Pulling brings their commits in. A forced push would overwrite them.

## Pull requests

A **pull request** asks for your branch to be merged. It is a feature of hosts such as GitHub, not of Git itself. Others read the changes, comment and approve, and automated checks run before the merge.

Small pull requests are easier to review.

?> What is a pull request mainly for?
- Downloading commits
+ Having changes reviewed before they are merged
- Creating a repository
hint: It is a conversation about a change.
why: It shows the changes and collects review and checks before the merge.
