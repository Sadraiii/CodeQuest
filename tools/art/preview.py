"""Writes preview.html with every drawing on light and dark, for a look before build.py replaces the sheet."""
import sys
from lint import POSES
from heroes import HEROES, BOX
from bosses import BOSSES

figures = [(n, BOX, f()) for n, f in HEROES.items()] + [(n, v, f()) for n, (v, f) in BOSSES.items()] + [(n, v, b) for n, (v, b) in POSES.items()]
half = "".join(f'<svg viewBox="{v}" height="200">{b}</svg>' for _, v, b in figures)
tiny = "".join(f'<svg viewBox="{v}" height="48">{b}</svg>' for _, v, b in figures)
open(sys.argv[1], "w").write(f'<body style="margin:0"><div style="--vest:#2b2140;background:#fffdf7;padding:16px">{half}<br>{tiny}</div><div style="--vest:#54467a;background:#1c1726;padding:16px">{half}</div>')

from lands import LANDS, GLYPHS, soil
from props import PROPS
css = open(sys.argv[2]).read()
def land(n, f): return f'<div data-region="{n}" style="margin:6px;display:inline-block;background:var(--soil);width:700px"><svg viewBox="0 0 1200 400" width="700" style="background:var(--sky);display:block">{f()}</svg><svg viewBox="0 0 1200 400" width="700" style="display:block;font:700 34px monospace"><g fill="var(--soil2)" >{soil(n)}</g></svg></div>'
lands = "".join(land(n, f) for n, f in LANDS.items())
props = "".join(f'<svg viewBox="{v}" height="{h}">{f()}</svg>' for h in (96, 24) for v, f in PROPS.values())
open(sys.argv[1] + ".lands.html", "w").write(f'<style>{css}</style><div style="color-scheme:light">{lands}</div><div style="color-scheme:light;--vest:#2b2140">{props}</div><div style="color-scheme:dark;background:#1c1726;--vest:#54467a">{lands}{props}</div>')
