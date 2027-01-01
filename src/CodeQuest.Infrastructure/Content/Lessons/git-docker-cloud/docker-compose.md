## Several containers

An app is often more than one container: a web server and a database. **Docker Compose** describes them in one file, `compose.yaml`.

```yaml
services:
  web:
    build: .
    ports:
      - "8080:8000"
  db:
    image: postgres:18
    environment:
      POSTGRES_PASSWORD: ${DB_PASSWORD}
    volumes:
      - data:/var/lib/postgresql
volumes:
  data:
```

Each entry under `services` is one part of the app.

?> What does a Compose file describe?
+ The containers of one app and how they are set up
- The history of the code
- The layers of a single image only
hint: Look at the word `services`.
why: One file lists the services with their images, ports, volumes and settings.

## Up and down

```text
docker compose up -d
docker compose logs web
docker compose down
```

`up` creates and starts everything, `-d` in the background. `down` stops and removes the containers. Named volumes stay, unless you add `-v`.

?> After `docker compose down`, is the database's named volume still there?
+ Yes, unless you added -v
- No, down deletes everything
- Only if the containers still run
hint: Data is kept on purpose.
why: `down` leaves named volumes. `down -v` removes them and the data.

## Finding each other

Services on the same Compose network reach each other by service name. The web app connects to the host `db`, not to `localhost`, which inside a container means that container itself.

`depends_on` starts services in order, but it does not wait for a database to be **ready** unless you add a health check and `condition: service_healthy`.

?> Which host name does `web` use to reach the database above?
- localhost
+ db
- postgres:18
hint: It is the name of the service.
why: Compose gives each service a name on the network.
