"""Draws everything and writes ArtSheet.razor, the favicon and the numbers Sprite.razor needs.

    pip install shapely
    python tools/art/build.py
"""
import pathlib
import re

from bosses import BOSSES, seen
from folk import FOLK
from heroes import BOX, HEROES
from lands import GLYPHS, LANDS, soil
from lint import POSES
from props import PROPS
from rooms import ROOMS
from shapes import symbol
from things import THINGS
from wardrobe import lint_wears, parts

WEB = pathlib.Path(__file__).parents[2] / "src" / "CodeQuest.Web"
HEAD = """@* Every drawing in CodeQuest, as SVG symbols. App.razor includes this once per page, and <Sprite> and <Landscape>
   refer to it, so the art never travels over the circuit. Made by tools/art/build.py: change the drawings there. *@
<svg width="0" height="0" style="position:absolute" aria-hidden="true" focusable="false">
"""

symbols = [(n, BOX, f()) for n, f in HEROES.items()]
symbols += [(n, BOX, body) for n, body in parts()]
for n, (v, f) in BOSSES.items():
    seen.clear()
    symbols += [(n, v, f()), (n.replace("fig-", "eyes-"), v, "".join(seen))]
symbols += [(n, v, f()) for n, (v, f) in PROPS.items()]
symbols += [(n, v, body) for n, (v, body) in POSES.items()]
symbols += [(n, POSES[n.rsplit("-", 1)[0]][0], body) for n, body in lint_wears()]
symbols += [(n, v, f()) for n, (v, f) in (FOLK | ROOMS).items()]
symbols += [(f"thing-{n}", "0 0 80 80", f()) for region in THINGS.values() for n, f in region.items()]
symbols += [(f"land-{n}", "0 0 1200 520", f()) for n, f in LANDS.items()]
symbols += [(f"soil-{n}", "0 0 1200 400", soil(n)) for n in GLYPHS]


def razor(body):
    return re.sub(r"<text.*?</text>", lambda m: '@((MarkupString)"' + m[0].replace('"', '\\"') + '")', body)


(WEB / "Components/Shared/ArtSheet.razor").write_text(HEAD + re.sub(r'-(lamp|bobble|flower|sunhat)" viewBox', r'-\1" overflow="visible" viewBox', "\n".join(symbol(n, v, razor(b)) for n, v, b in symbols)) + "\n</svg>\n")
logo = PROPS["logo"][1]().replace("var(--vest)", "#2b2140")
(WEB / "wwwroot/favicon.svg").write_text(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 48 48">{logo}</svg>\n')
for name, viewbox, _ in symbols:
    if not name.startswith(("land-", "soil-")):
        print(name, *viewbox.split()[2:])
