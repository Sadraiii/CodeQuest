## Continuous integration

**CI** builds and tests every change automatically, so a mistake is found while it is small. On GitHub, a **workflow** in `.github/workflows` does this.

```yaml
name: tests
on: [push, pull_request]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v5
      - run: python -m unittest
```

?> When does the workflow above run?
+ On every push and pull request
- Only when started by hand
- Once a week
hint: Read the `on` line.
why: `on` lists the events that start it.

## Continuous delivery

**CD** takes a change that passed and gets it ready to release, or releases it. With continuous **delivery** a person presses the button. With continuous **deployment** it goes live by itself.

Build once, and move the same image from test to production, so you release what you tested.

?> Why release the same image you tested?
+ A rebuild could give something different
- Images can only be built once
- It makes the tests run faster
hint: What could change between two builds?
why: Dependencies or base images may have moved on. The tested image is the known one.

## Secrets and rollback

Keep keys and passwords in the platform's **secrets**, not in the repository. Give a pipeline only the access it needs.

Have a way back: deploy the previous version if the new one fails.

?> Where should a deploy key live?
- In the workflow file
+ In the pipeline's secret store
- In the README
hint: Files in the repository are shared with everyone who can read it.
why: A secret store hands the value to the job without putting it in the code.
