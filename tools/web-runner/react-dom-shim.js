// A small page for React to render into, inside a worker. It has to exist before react-dom is loaded.
import { parseHTML } from 'linkedom';

const window = parseHTML('<!doctype html><html><body><div id="root"></div></body></html>');
for (const name of ['document', 'Node', 'Element', 'HTMLElement', 'HTMLIFrameElement', 'Event', 'Text', 'Comment']) {
    if (window[name]) globalThis[name] = window[name];
}
globalThis.window = globalThis;
globalThis.HTMLIFrameElement ??= class { };
globalThis.cqDocument = window.document;
globalThis.cqEvent = window.Event;
