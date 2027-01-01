#!/usr/bin/env python3
"""Makes the widgets' pictures, colours and fonts from the web app's, so both stay alike.

    pip install resvg-py fonttools brotli
    python tools/mobile/render_widget_assets.py

Reads ArtSheet.razor (drawings), app.css (colour tokens) and wwwroot/fonts, writes
src/CodeQuest.Widgets/Resources. Run it again after changing any of those, and commit the result.
"""

import io
import json
import pathlib
import re
import shutil

import resvg_py
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

ROOT = pathlib.Path(__file__).resolve().parents[2]
WEB = ROOT / "src/CodeQuest.Web"
OUT = ROOT / "src/CodeQuest.Widgets/Resources"
ASSETS = OUT / "Assets.xcassets"
INFO = {"author": "xcode", "version": 1}

# Asset name: (symbol in ArtSheet, width in points). Heights follow the drawing.
PICTURES = {"Lint": ("lint", 112), "LintPoint": ("lint-point", 112), "Flame": ("prop-flame", 24)}
# Colour set name: token in app.css.
TOKENS = {
    "Bg": "bg", "Text": "text", "TextMuted": "text-muted", "RedText": "red-text",
    "Green": "green", "Track": "field-2", "Rule": "rule", "GoodField": "good-field",
}
REGIONS = ["python", "csharp", "blazor", "rest-apis", "cybersecurity", "machine-learning", "algorithms", "architecture", "networking", "sql", "git-docker-cloud", "javascript", "html-css", "react"]
# File and PostScript name: (web font, weight).
FONTS = {
    "Gabarito-Bold": ("gabarito", 700), "Gabarito-ExtraBold": ("gabarito", 800),
    "HankenGrotesk-Regular": ("hanken-grotesk", 400), "HankenGrotesk-SemiBold": ("hanken-grotesk", 600),
}


def write_json(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8", newline="\n")


def themes(value):
    """A CSS colour as (light, dark)."""
    both = re.fullmatch(r"light-dark\((#[0-9a-f]{6}),\s*(#[0-9a-f]{6})\)", value)
    if both:
        return both[1], both[2]
    if not re.fullmatch(r"#[0-9a-f]{6}", value):
        raise ValueError(f"Not a plain colour: {value}")
    return value, value


def token(css, name):
    return themes(re.search(rf"(?m)^\s*--{name}:\s*([^;]+);", css)[1].strip())


def region_token(css, region, name):
    rule = re.search(rf'(?m)^\[data-region="{region}"\] \{{(.*)\}}', css)[1]
    return themes(re.search(rf"(?<![\w-])--{name}:\s*([^;]+);", rule)[1].strip())


def colour_set(name, pair):
    def entry(hex_colour, dark):
        components = {"red": f"0x{hex_colour[1:3]}", "green": f"0x{hex_colour[3:5]}",
                      "blue": f"0x{hex_colour[5:7]}", "alpha": "1.000"}
        out = {"idiom": "universal", "color": {"color-space": "srgb", "components": components}}
        if dark:
            out["appearances"] = [{"appearance": "luminosity", "value": "dark"}]
        return out

    write_json(ASSETS / f"{name}.colorset/Contents.json",
               {"info": INFO, "colors": [entry(pair[0], False), entry(pair[1], True)]})


def image_set(name, symbol, points, sheet, vest):
    viewbox, body = re.search(rf'<symbol id="{symbol}" viewBox="([^"]+)">\n(.*?)\n</symbol>', sheet, re.S).groups()
    _, _, width, height = map(float, viewbox.split())
    folder = ASSETS / f"{name}.imageset"
    folder.mkdir(parents=True, exist_ok=True)
    images = []
    themed = "var(--vest)" in body
    for dark in ((False, True) if themed else (False,)):
        art = body.replace("var(--vest)", vest[dark])
        if "var(--" in art:
            raise ValueError(f"{symbol} uses a CSS variable this script doesn't know")
        for scale in (2, 3):
            svg = (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{viewbox}" '
                   f'width="{points * scale}" height="{round(points * scale * height / width)}">{art}</svg>')
            file = f"{name}{'-dark' if dark else ''}@{scale}x.png"
            (folder / file).write_bytes(bytes(resvg_py.svg_to_bytes(svg_string=svg)))
            image = {"idiom": "universal", "scale": f"{scale}x", "filename": file}
            if dark:
                image["appearances"] = [{"appearance": "luminosity", "value": "dark"}]
            images.append(image)
    write_json(folder / "Contents.json", {"info": INFO, "images": images})


def font(name, source, weight):
    """One weight of a variable web font as a TrueType file that iOS can load by name."""
    variable = TTFont(WEB / f"wwwroot/fonts/{source}.woff2", recalcTimestamp=False)
    static = instantiateVariableFont(variable, {"wght": weight})
    static.flavor = None
    family, style = name.split("-")
    names = static["name"]
    names.names = [n for n in names.names if n.nameID not in (1, 2, 3, 4, 6, 16, 17, 25)]
    for name_id, value in ((1, f"{family} {style}"), (2, "Regular"), (3, name), (4, f"{family} {style}"), (6, name)):
        names.setName(value, name_id, 3, 1, 0x409)
    buffer = io.BytesIO()
    static.save(buffer)
    (OUT / "Fonts" / f"{name}.ttf").write_bytes(buffer.getvalue())


def main():
    sheet = (WEB / "Components/Shared/ArtSheet.razor").read_text(encoding="utf-8")
    css = (WEB / "wwwroot/app.css").read_text(encoding="utf-8")

    shutil.rmtree(OUT, ignore_errors=True)
    (OUT / "Fonts").mkdir(parents=True)
    write_json(ASSETS / "Contents.json", {"info": INFO})

    for name, (symbol, points) in PICTURES.items():
        image_set(name, symbol, points, sheet, token(css, "vest"))
    for name, value in TOKENS.items():
        colour_set(name, token(css, value))
    for region in REGIONS:
        camel = "".join(part.capitalize() for part in region.split("-"))
        colour_set(f"Sky{camel}", region_token(css, region, "sky"))
        colour_set(f"SkyInk{camel}", region_token(css, region, "sky-ink"))
    for name, (source, weight) in FONTS.items():
        font(name, source, weight)
    for licence in ("Gabarito-OFL.txt", "HankenGrotesk-OFL.txt"):
        shutil.copy(WEB / "wwwroot/fonts" / licence, OUT / "Fonts" / licence)
    print(f"Wrote {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
