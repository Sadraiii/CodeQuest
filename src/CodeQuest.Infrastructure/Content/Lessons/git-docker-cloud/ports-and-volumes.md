## Ports

A program in a container listens on a port inside the container. To reach it from your computer, **publish** the port:

```text
docker run -p 8080:80 nginx
```

The order is `host:container`. Open `localhost:8080` and you reach port 80 inside.

?> With `-p 3000:5000`, which port do you open in the browser?
+ 3000
- 5000
- 80
hint: The host comes first.
why: The host's 3000 is forwarded to 5000 in the container.

## Volumes

A **volume** is storage that Docker keeps outside the container, so data survives when the container is replaced.

```text
docker run -e POSTGRES_PASSWORD=change-me -v data:/var/lib/postgresql postgres:18
```

The `postgres` image also needs a password to start its first database, here passed as a setting with `-e`.

A **bind mount** instead puts a folder from your computer into the container, which is handy while developing.

?> Why give a database a volume?
- To make it start faster
+ So its data survives when the container is removed
- To publish its port
hint: Containers are meant to be replaced.
why: Without a volume the data stays with that container. A volume outlives it.

## Settings

Pass settings that differ between places as **environment variables**:

```text
docker run -e GREETING=hej my-app
```

The same image then works on your laptop and in production. Passwords should come from a secret store, not from the image.

?> Why set an address with an environment variable instead of writing it in the image?
+ One image can then run in different places
- Images can't contain text
- It makes the image private
hint: Test and production use different addresses.
why: The build stays the same, and each place supplies its own settings.
