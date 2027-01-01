// Module worker that hosts the .NET runtime and runs one job at a time. See codequest-csharp.js.
let exports;
let exitCode = null;
let aborted = false;
let remaining = 0;
let running = null; // index of the run in progress
let stackOverflow = false;
let backgroundCrash = false; // an exception escaped outside Main, e.g. from an async void method

// The runtime only says so on the console, and gives no details.
const warn = console.warn.bind(console);
console.warn = (...args) => {
    backgroundCrash ||= args.some((a) => String(a).includes('BackgroundJobHandler failed'));
    warn(...args);
};

const post = (message) => self.postMessage(message);

async function boot(maxMemoryMb) {
    const { dotnet } = await import('./_framework/dotnet.js');
    const runtime = await dotnet
        .withEnvironmentVariable('MONO_GC_PARAMS', `max-heap-size=${maxMemoryMb}m`)
        .withModuleConfig({
            // Environment.Exit, or a crash the runtime can't recover from, ends the runtime.
            onExit: (code) => {
                exitCode = code;
                // Deferred so the runtime can finish saying why it stopped.
                if (running !== null) setTimeout(() => endRun(exitReply(code)));
            },
            // The runtime reports a stack overflow as thousands of lines on the console.
            print: () => { },
            printErr: (line) => { stackOverflow ||= String(line).includes('StackOverflow'); },
        })
        .create();

    runtime.setModuleImports('codequest', {
        output(text, isError) {
            if (aborted) return;
            const cut = text.length > remaining;
            if (cut) text = text.slice(0, remaining);
            remaining -= text.length;
            post({ type: 'output', text, isError });
            if (cut) abort('OutputLimit');
        },
        abort,
    });

    const config = runtime.getConfig();
    const all = await runtime.getAssemblyExports(config.mainAssemblyName);
    exports = all.CodeQuest.Runner.Wasm.RunnerExports;
}

// Ask the page to terminate this worker, then stay here so the program can't carry on (or catch anything).
function abort(status) {
    aborted = true;
    post({ type: 'abort', status });
    for (;;) { /* waiting to be terminated */ }
}

function endRun(reply) {
    if (running === null) return;
    post({ type: 'run-end', index: running, reply });
    running = null;
}

function exitReply(code) {
    if (stackOverflow) {
        post({ type: 'output', text: 'Stack overflow.\n', isError: true });
        code = 134;
    } else if (backgroundCrash) {
        post({ type: 'output', text: 'Unhandled exception. An exception was thrown outside Main, for example from an async void method.\n', isError: true });
        code = 134;
    }
    return { status: code === 0 ? 'Success' : 'RuntimeError', exitCode: code, diagnostics: [], dirty: true };
}

// addEventListener, not self.onmessage: the .NET runtime never finishes starting if onmessage is assigned.
self.addEventListener('message', async ({ data }) => {
    try {
        if (data.type === 'boot') {
            await boot(data.maxMemoryMb);
            post({ type: 'ready', description: exports.Describe() });
            // Workers are replaced after every job, so pay for the compiler's first use now, not when Run is
            // tapped. After 'ready', so nothing waits for it except a job, which queues behind it.
            exports.Compile(JSON.stringify([{ name: 'Program.cs', content: 'Console.WriteLine("warm up");' }]));
            return;
        }

        const { files, inputs, start, maxOutputChars } = data;
        const compiled = JSON.parse(exports.Compile(JSON.stringify(files)));
        post({ type: 'compiled', ...compiled });
        if (!compiled.success) return;

        for (let index = start; index < inputs.length; index++) {
            remaining = maxOutputChars;
            exitCode = null;
            running = index;
            post({ type: 'run-start', index });
            let reply;
            try {
                reply = JSON.parse(await exports.Run(inputs[index]));
            } catch (error) {
                if (running === null) return; // onExit already reported it
                reply = crashReply(error);
            }
            endRun(reply);
            if (reply.dirty || exitCode !== null) return; // the page starts a fresh worker for the inputs that are left
        }
        post({ type: 'done' });
    } catch (error) {
        post({ type: 'failed', message: String(error?.message ?? error) });
    }
});

// The runtime itself gave up: Environment.Exit, a stack overflow, or running out of memory.
function crashReply(error) {
    if (exitCode !== null || error?.name === 'ExitStatus') return exitReply(exitCode ?? error.status);
    const text = String(error?.message ?? error);
    const stack = error instanceof RangeError || /call stack|too much recursion/i.test(text);
    const memory = /out of memory|OutOfMemory/i.test(text);
    post({ type: 'output', text: stack ? 'Stack overflow.\n' : `${text}\n`, isError: true });
    return { status: memory ? 'MemoryLimit' : 'RuntimeError', exitCode: memory ? null : 134, diagnostics: [], dirty: true };
}

// Exceptions thrown from timers or queued callbacks land here, not in the awaited run.
self.addEventListener('unhandledrejection', (event) => post({ type: 'failed', message: String(event.reason?.message ?? event.reason) }));
