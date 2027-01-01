## Continuous integration

**CI** bygger og tester hver ændring automatisk, så en fejl findes, mens den er lille. På GitHub gør et **workflow** i `.github/workflows` det.

```yaml
name: tests
on: [push, pull_request]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: python -m unittest
```

?> Hvornår kører workflowet ovenfor?
+ Ved hver push og pull request
- Kun når det startes i hånden
- En gang om ugen
hint: Læs linjen med `on`.
why: `on` lister de hændelser, der starter det.

## Continuous delivery

**CD** tager en ændring, der bestod, og gør den klar til udgivelse, eller udgiver den. Med continuous **delivery** trykker en person på knappen. Med continuous **deployment** går den live af sig selv.

Byg én gang, og flyt det samme image fra test til produktion, så du udgiver det, du testede.

?> Hvorfor udgive det samme image, som du testede?
+ Et nyt build kunne give noget andet
- Images kan kun bygges én gang
- Det får testene til at køre hurtigere
hint: Hvad kan ændre sig mellem to builds?
why: Afhængigheder eller base-images kan have flyttet sig. Det testede image kender du.

## Hemmeligheder og rollback

Gem nøgler og adgangskoder i platformens **secrets**, ikke i repositoriet. Giv en pipeline kun den adgang, den har brug for.

Hav en vej tilbage: udrul den forrige version, hvis den nye fejler.

?> Hvor skal en deploy-nøgle ligge?
- I workflow-filen
+ I pipelinens hemmelighedslager
- I README
hint: Filer i repositoriet deles med alle, der kan læse det.
why: Et hemmelighedslager giver jobbet værdien uden at lægge den i koden.
