## The same everywhere

"It works on my machine" often means the other machine has different software. A **container** is a running process with its own files and settings, kept apart from the rest of the computer. It carries what the program needs.

A virtual machine runs a whole operating system of its own. Containers share the host's kernel, so they start fast and use less.

On Windows and macOS, Docker runs Linux containers inside a small virtual machine.

?> What do Linux containers on one host share?
+ The host's kernel
- One file system for all their files
- Nothing, each boots its own kernel
hint: This is why they start so quickly.
why: Containers isolate processes but use the same kernel. A virtual machine boots its own.

## Images

An **image** is the read-only package a container is made from: files, libraries and the command to run. One image can start many containers.

Images are stored in a **registry**, such as Docker Hub, and named with a tag: `python:3.14-slim`.

?> How are images and containers related?
- A container is used to build every image file
+ A container is a running instance of an image
- They are two names for one thing
hint: Think of a class and its objects.
why: The image is the template. Each container started from it runs on its own.

## Running one

```text
docker run --rm python:3.14-slim python -c "print(6 * 7)"
```

Docker downloads the image if it is missing, starts a container, runs the command and, because of `--rm`, removes the container afterwards. Files a container writes are lost when it is removed, unless you keep them in a volume.

?> A container writes a file to its own file system and is then removed. Where is the file?
+ Gone with the container
- Saved into the image
- Copied to your desktop
hint: The image is read-only.
why: A container's changes live in its own writable layer, which is deleted with it.
