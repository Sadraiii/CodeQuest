## Flere containere

En app er ofte mere end én container: en webserver og en database. **Docker Compose** beskriver dem i én fil, `compose.yaml`.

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

Hvert punkt under `services` er en del af appen.

?> Hvad beskriver en Compose-fil?
+ Containerne i én app, og hvordan de er sat op
- Kodens historik
- Kun lagene i ét image
hint: Kig på ordet `services`.
why: Én fil lister servicerne med deres images, porte, volumes og indstillinger.

## Op og ned

```text
docker compose up -d
docker compose logs web
docker compose down
```

`up` opretter og starter det hele, `-d` i baggrunden. `down` stopper og fjerner containerne. Navngivne volumes bliver, medmindre du tilføjer `-v`.

?> Er databasens navngivne volume der stadig efter `docker compose down`?
+ Ja, medmindre du tilføjede -v
- Nej, down sletter alt
- Kun hvis containerne stadig kører
hint: Data beholdes med vilje.
why: `down` lader navngivne volumes være. `down -v` fjerner dem og data.

## Find hinanden

Services på samme Compose-netværk når hinanden via servicenavnet. Webappen forbinder til værten `db`, ikke til `localhost`, der inde i en container betyder containeren selv.

`depends_on` starter services i rækkefølge, men venter ikke på, at en database er **klar**, medmindre du tilføjer et health check og `condition: service_healthy`.

?> Hvilket værtsnavn bruger `web` til at nå databasen ovenfor?
- localhost
+ db
- postgres:18
hint: Det er navnet på servicen.
why: Compose giver hver service et navn på netværket.
