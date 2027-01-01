## A recipe

A **Dockerfile** says how to build an image, one instruction at a time.

```dockerfile
FROM python:3.14-slim
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY . .
CMD ["python", "app.py"]
```

`FROM` picks the base image, `COPY` adds your files, `RUN` runs a command **while building**, and `CMD` sets what runs **when a container starts**.

```text
docker build -t my-app .
```

?> When does the `RUN` line run?
+ While the image is built
- Each time a container starts
- Only when you delete the image
hint: Its result becomes part of the image.
why: `RUN` happens at build time. `CMD` is the default for start time.

## Layers and cache

Each step's result is kept. On the next build Docker reuses it, until it meets a step whose instruction or copied files changed. Everything after that step is built again.

So copy the list of dependencies first, install, and copy the code afterwards. Then editing code doesn't reinstall packages.

?> You change only `app.py` and rebuild the file above. Is `pip install` run again?
- Yes, every build starts from nothing
+ No, that step comes from the cache
- Only with a network
hint: Which files did the earlier steps copy?
why: `requirements.txt` is unchanged, so the steps up to the install are reused.

## Small and safe

- A `.dockerignore` file keeps files such as `.git` and secrets out of the build.
- A **multi-stage build** compiles in one stage and copies only the result into a small final image.
- `USER` runs the program as a user without administrator rights.

Never write a password into a Dockerfile: anyone with the image can find it.

?> What is a multi-stage build mainly for?
+ Leaving build tools out of the final image
- Running several containers at once
- Saving passwords safely
hint: Compilers are needed to build, not to run.
why: Only what you copy into the last stage ends up in the image you ship.
