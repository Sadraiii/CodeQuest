// The moving pictures in lessons. A scene is a list of things and, for each line of code, what happens to them.
// Everything on the stage has a state (where it is, how visible, which colour). A move changes that state, and the
// picture glides from the old one to the new one, so skipping, repeating or starting over is only a matter of
// drawing another state. The scenes are in Content/Scenes, and their README explains the words.
window.scenes = (() => {
    const NS = "http://www.w3.org/2000/svg", FLOOR = 428, REST = 320;
    const LAYERS = ["zone", "curve", "thread", "sign", "gate", "bar", "back", "card", "front", "dot", "tag", "chip"];
    const POSES = { lint: [0, 0, 172, 183], point: [0, 0, 193, 183], hint: [0, 0, 193, 183], cheer: [0, -9, 181, 192], think: [0, 0, 172, 183], brave: [-10, -12, 210, 195], rest: [12, 20, 168, 163] };

    const make = (name, parent, attributes = {}) => {
        const node = document.createElementNS(NS, name);
        for (const key in attributes) { node.setAttribute(key, attributes[key]); }
        parent.append(node);
        return node;
    };
    // The app's box: one sharp corner and three round ones, drawn around its middle.
    const leaf = (w, h, r = 14) => `M${-w / 2} ${-h / 2 + 4}a4 4 0 0 1 4-4H${w / 2 - r}a${r} ${r} 0 0 1 ${r} ${r}V${h / 2 - r}a${r} ${r} 0 0 1 ${-r} ${r}H${-w / 2 + r}a${r} ${r} 0 0 1 ${-r} ${-r}z`;
    const say = (group, text, y, size, kind) => {
        const lines = text.split("\n");
        const node = make("text", group, { class: kind, "font-size": size });
        lines.forEach((line, i) => { make("tspan", node, { x: 0, y: y + (i - (lines.length - 1) / 2) * size * 1.12 + size * 0.34 }).textContent = line; });
        return node;
    };
    const longest = (text) => Math.max(...text.split("\n").map((line) => line.length));

    // Text can change, and then the thing around it has to fit again.
    const paint = {
        card(group, text) {
            const n = longest(text), two = text.includes("\n"), size = two ? 19 : n > 9 ? 19 : 25;
            const w = Math.max(76, n * size * 0.6 + 26);
            make("path", group, { class: "paper", d: leaf(w, 80) });
            say(group, text, 0, size, "on-paper");
        },
        tag(group, text) {
            const n = longest(text), lines = text.split("\n").length;
            make("path", group, { class: "label", d: leaf(n * 12 + 28, 22 + lines * 22, 12) });
            say(group, text, 0, 20, "on-label");
        },
        chip(group, text) {
            const w = Math.max(56, longest(text) * 13.2 + 26);
            make("rect", group, { class: "spot", x: -w / 2, y: -28, width: w, height: 56, rx: 28 });
            say(group, text, 0, 22, "on-spot");
        },
        dot(group, text) {
            make("circle", group, { class: "spot", r: text ? 19 : 12 });
            if (text) { say(group, text, 0, 19, "on-spot"); }
        },
        sign(group, text, actor) {
            const [, , w, h] = actor.at, heading = actor.text;
            make("path", group, { class: "board", d: leaf(w, h, 18) });
            if (heading) { say(group, heading, -h / 2 + 22, 18, "board-name"); }
            if (text) { say(group, text, heading ? 14 : 0, longest(text) * 13.4 > w - 16 ? 17 : 22, "on-board"); }
        },
        zone(group, text, actor) {
            const [, , w, h] = actor.at;
            make("path", group, { class: "field", d: leaf(w, h, 22) });
            if (text) { say(group, text, -h / 2 + 22, 19, "field-name"); }
        },
        bar(group, text, actor, state) {
            make("path", group, { class: "spot", d: `M0 ${-actor.at[2] / 2}H${state.w}V${actor.at[2] / 2}H0z` });
            if (text) { make("text", group, { class: "field-name", "font-size": 19, x: state.w + 10, y: 6, style: "text-anchor:start" }).textContent = text; }
        },
        gate(group, text, actor, state) {
            make("path", group, { class: "dark", d: "M-52 0V-150H52V0z" });
            make("path", group, { class: "door", d: `M-42 0V-140H${-42 + 84 * (1 - 0.86 * state.open)}V0z` });
            if (text) { say(group, text, -172, 19, "field-name"); }
        },
    };

    const same = (a, b) => a.text === b.text && a.w === b.w && a.open === b.open;
    const glide = ["x", "y", "k", "o", "w", "open", "x2", "y2"];

    function mount(root, scene, words) {
        const stage = root.querySelector("svg"), caption = root.querySelector(".scene-say"), next = root.querySelector(".scene-next"), again = root.querySelector(".scene-again");
        const lines = [...root.querySelectorAll(".scene-code li")], calm = matchMedia("(prefers-reduced-motion: reduce)");
        stage.replaceChildren();
        make("path", stage, { class: "seam", d: "M0 60C150 34 280 82 440 56S650 44 720 62V160C570 146 400 180 236 154S66 150 0 168z" });
        make("path", stage, { class: "room", d: "M22 440L18 190C22 72 150 24 362 24S700 72 702 190L698 440z" });
        make("path", stage, { class: "seam", d: "M0 440H720V480H0z" });
        const lint = make("g", stage), layers = {};
        for (const name of LAYERS) { layers[name] = make("g", stage); }

        const actors = {}, first = {};
        for (const actor of scene.actors) {
            const { kind, id, at, text } = actor, nodes = [];
            if (kind === "box") {
                const w = at[1] ?? 136, size = text.length * 13.2 > w - 12 ? 17 : 21;
                const back = make("g", layers.back), front = make("g", layers.front);
                make("path", back, { class: "dark", d: `M${-w / 2 + 6}-88H${w / 2 - 6}V0H${-w / 2 + 6}z` });
                make("path", front, { class: "box", d: `M${-w / 2 + 2}-64H${w / 2 - 2}L${w / 2 - 8} 0H${-w / 2 + 8}z` });
                make("path", front, { class: "rim", d: `M${-w / 2 - 2}-74H${w / 2 + 2}V-55H${-w / 2 - 2}z` });
                say(front, text, -28, size, "on-label");
                nodes.push(back, front);
                first[id] = { x: at[0], y: FLOOR };
            } else if (kind === "thread" || kind === "curve") {
                nodes.push(make(kind === "thread" ? "line" : "polyline", layers[kind], { class: "thread" }));
                if (kind === "curve") { nodes[0].setAttribute("points", at.join(" ")); }
                first[id] = kind === "thread" ? { x: at[0], y: at[1], x2: at[2], y2: at[3] } : {};
            } else {
                nodes.push(make("g", layers[kind]));
                first[id] = kind === "sign" || kind === "zone" ? { x: at[0] + at[2] / 2, y: at[1] + at[3] / 2 } : kind === "gate" ? { x: at[0], y: FLOOR + 6 } : { x: at[0] ?? 360, y: at[1] ?? 200 };
            }
            actors[id] = { ...actor, nodes, drawn: null };
            first[id] = { x: 0, y: 0, x2: 0, y2: 0, k: 1, o: 0, w: 0, open: 0, tint: "", text: kind === "sign" ? "" : text, ...first[id] };
        }
        first.lint = "lint";

        const draw = (all) => {
            for (const id in actors) {
                const actor = actors[id], s = all[id], [node] = actor.nodes;
                if (actor.kind === "thread") {
                    for (const [name, value] of [["x1", s.x], ["y1", s.y], ["x2", s.x2], ["y2", s.y2]]) { node.setAttribute(name, value); }
                } else if (paint[actor.kind] && !(actor.drawn && same(actor.drawn, s))) {
                    node.replaceChildren();
                    paint[actor.kind](node, s.text, actor, s);
                    actor.drawn = s;
                }
                for (const part of actor.nodes) {
                    if (actor.kind !== "thread" && actor.kind !== "curve") { part.setAttribute("transform", `translate(${s.x} ${s.y}) scale(${s.k})`); }
                    part.setAttribute("opacity", s.o);
                    part.setAttribute("data-tint", s.tint);
                }
            }
            if (lint.dataset.pose !== all.lint) {
                lint.dataset.pose = all.lint;
                const [x, y, width, height] = POSES[all.lint];
                lint.replaceChildren();
                make("use", lint, { href: all.lint === "lint" ? "#lint" : `#lint-${all.lint}`, x: 6 + x, y: 252 + y, width, height });
            }
        };

        // What a move leads to, and how it gets there: a list of [state, milliseconds].
        const lead = (all, move) => {
            const after = { ...all }, change = (id, what) => { after[id] = { ...after[id], ...what }; };
            const [id, into] = move.ids, [x, y, k] = move.at;
            const via = (...stops) => stops.map(([what, ms, ease]) => { change(id, what); return [{ ...after }, ms, ease]; });
            switch (move.do) {
                case "show": {
                    const from = {};
                    for (const one of move.ids) {
                        if (x !== undefined) { change(one, { x, y }); }
                        from[one] = { ...after[one], o: 0, k: after[one].k * (["zone", "sign"].includes(actors[one].kind) ? 1 : 0.7) };
                        change(one, { o: 1 });
                    }
                    return [[{ ...after, ...from }, 0], [after, 340]];
                }
                case "hide": move.ids.forEach((one) => change(one, { o: 0 })); return [[after, 260]];
                case "move": change(id, { x, y, o: 1, ...(k ? { k } : {}) }); return [[after, 620]];
                case "drop": {
                    const to = after[into].x;
                    return all[id].o ? via([{ x: to, y: 226 }, 480], [{ y: REST }, 380, "in"]) : via([{ x: to, y: 200, k: 1 }, 0], [{ y: 226, o: 1 }, 260], [{ y: REST }, 380, "in"]);
                }
                case "lift": return via([{ y: 226 }, 520]);
                case "text": return via([{ text: move.text, k: 1.2 * all[id].k }, 0], [{ k: all[id].k }, 320]);
                case "print": change(id, { text: all[id].text ? `${all[id].text}\n${move.text}` : move.text }); return [[after, 200]];
                case "good": case "bad": case "quiet": case "one": case "two": case "plain":
                    move.ids.forEach((one) => change(one, { tint: move.do === "plain" ? "" : move.do })); return [[after, 200]];
                case "open": move.ids.forEach((one) => change(one, { open: 1 })); return [[after, 420]];
                case "shut": move.ids.forEach((one) => change(one, { open: 0 })); return [[after, 420]];
                case "shake": { const at = all[id].x; return via([{ x: at - 12 }, 70], [{ x: at + 12 }, 110], [{ x: at - 7 }, 90], [{ x: at }, 80]); }
                case "nod": { const at = all[id].y; return via([{ y: at - 12 }, 170], [{ y: at }, 190, "in"]); }
                case "grow": change(id, { w: x }); return [[after, 620]];
                case "bend": change(id, { x: move.at[0], y: move.at[1], x2: move.at[2], y2: move.at[3] }); return [[after, 700]];
                case "lint": after.lint = move.text; return [[after, 60]];
                default: return [[after, move.at[0] ?? 0]];
            }
        };
        const settle = (all, moves) => moves.reduce((now, move) => lead(now, move).at(-1)[0], all);

        // Moves marked "with" run beside the one before, each on its own things.
        const plan = (all, moves) => {
            const groups = [];
            for (const move of moves) { if (move.with && groups.length) { groups.at(-1).push(move); } else { groups.push([move]); } }
            return groups.map((group) => {
                const tracks = group.map((move) => { const from = all, stops = lead(all, move); all = settle(all, [move]); return { from, stops, ids: new Set(move.ids), lint: move.do === "lint" }; });
                return { tracks, after: all, ms: Math.max(...tracks.map((t) => t.stops.reduce((sum, stop) => sum + stop[1], 0))) };
            });
        };
        const between = (track, time) => {
            let from = track.from;
            for (const [to, ms, ease] of track.stops) {
                if (time < ms) {
                    const t = time / ms, e = ease === "in" ? t * t : 1 - (1 - t) ** 3, mixed = {};
                    for (const id of track.ids) {
                        mixed[id] = { ...to[id] };
                        for (const key of glide) { mixed[id][key] = from[id][key] + (to[id][key] - from[id][key]) * e; }
                    }
                    return mixed;
                }
                time -= ms;
                from = to;
            }
            const end = {};
            for (const id of track.ids) { end[id] = from[id]; }
            return track.lint ? { lint: from.lint } : end;
        };

        // rests[n] is the picture once n beats have run.
        const rests = [settle(first, scene.start)];
        for (const beat of scene.beats) { rests.push(settle(rests.at(-1), beat.moves)); }

        let step = 0, run = 0;
        const tell = () => {
            const beat = scene.beats[step - 1];
            caption.replaceChildren();
            (beat ? beat.say : words.start).split("`").forEach((part, i) => { if (i % 2) { const code = document.createElement("code"); code.textContent = part; caption.append(code); } else { caption.append(part); } });
            lines.forEach((line, i) => line.classList.toggle("on", !!beat && i + 1 >= beat.firstLine && i + 1 <= beat.lastLine));
            const list = lines[0]?.parentElement;
            if (beat && list && list.scrollHeight > list.clientHeight) { list.scrollTop = lines[beat.firstLine - 1].offsetTop - list.offsetTop - 30; }
            next.textContent = step === scene.beats.length ? words.restart : step ? words.next : words.first;
            again.disabled = !step;
        };
        const play = (to) => {
            const me = ++run;
            step = to;
            tell();
            if (!step || calm.matches) { draw(rests[step]); return; }
            const groups = plan(rests[step - 1], scene.beats[step - 1].moves);
            let started = null;
            draw(rests[step - 1]);
            const frame = (now) => {
                if (me !== run || !root.isConnected) { return; }
                started ??= now;
                let time = now - started, before = rests[step - 1];
                for (const group of groups) {
                    if (time < group.ms) {
                        draw(Object.assign({ ...before }, ...group.tracks.map((track) => between(track, time))));
                        requestAnimationFrame(frame);
                        return;
                    }
                    time -= group.ms;
                    before = group.after;
                }
                draw(rests[step]);
            };
            requestAnimationFrame(frame);
        };
        // The button is at the bottom and the picture at the top, so a press brings both into view.
        const press = (to) => {
            play(to);
            root.scrollIntoView({ block: "nearest", behavior: calm.matches ? "auto" : "smooth" });
        };
        next.onclick = () => press(step === scene.beats.length ? 0 : step + 1);
        again.onclick = () => press(step);
        root.play = play;
        tell();
        draw(rests[0]);
    }
    return { mount };
})();
