import './react-dom-shim.js';
import * as React from 'react';
import * as ReactDOM from 'react-dom';
import * as ReactDOMClient from 'react-dom/client';
import * as JsxRuntime from 'react/jsx-runtime';

globalThis.CQReact = {
    modules: { react: React, 'react-dom': ReactDOM, 'react-dom/client': ReactDOMClient, 'react/jsx-runtime': JsxRuntime },
    React, ReactDOM: { ...ReactDOM, startTransition: React.startTransition }, ReactDOMClient,
};
