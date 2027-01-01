# Loaded once into Pyodide by worker.js. run() behaves like `python3 -E -s -B main.py` in a fresh process,
# as far as one long-lived interpreter allows. Nothing here is visible to the learner's program.
def _make_runner():
    import atexit, builtins, gc, io, json, linecache, os, sys, types, warnings

    # CPython takes pbkdf2_hmac from OpenSSL, which Pyodide leaves out. Put it back on top of hmac.
    import hashlib, hmac

    def pbkdf2_hmac(hash_name, password, salt, iterations, dklen=None):
        if iterations < 1:
            raise ValueError("iteration value must be greater than 0.")
        keyed = hmac.new(bytes(memoryview(password)), None, hash_name)
        salt = bytes(memoryview(salt))
        length = keyed.digest_size if dklen is None else dklen
        if length < 1:
            raise ValueError("key length must be greater than 0.")
        key, block = b"", 0
        while len(key) < length:
            block += 1
            step = keyed.copy()
            step.update(salt + block.to_bytes(4, "big"))
            last = step.digest()
            total = int.from_bytes(last, "big")
            for _ in range(iterations - 1):
                step = keyed.copy()
                step.update(last)
                last = step.digest()
                total ^= int.from_bytes(last, "big")
            key += total.to_bytes(keyed.digest_size, "big")
        return key[:length]

    if not hasattr(hashlib, "pbkdf2_hmac"):
        hashlib.pbkdf2_hmac = pbkdf2_hmac

    home = "/tmp/codequest-run"
    # Modules that lead to JavaScript. The web worker is the real boundary; this keeps them out of reach
    # of ordinary code.
    blocked = frozenset({"js", "pyodide_js", "pyodide", "_pyodide", "_pyodide_core", "ctypes", "_ctypes", "micropip"})

    def is_blocked(name):
        return name.partition(".")[0] in blocked

    class Blocker:
        def find_spec(self, name, path=None, target=None):
            if is_blocked(name):
                raise ModuleNotFoundError(f"No module named '{name}'", name=name)
            return None

    # Pyodide swaps in browser-aware versions of these two; put CPython's own back.
    webloop = sys.modules.get("pyodide.webloop")
    if webloop is not None:
        import asyncio, asyncio.runners, time
        asyncio.run = asyncio.runners.run
        time.sleep = webloop._orig_sleep

    hidden = {name: module for name, module in sys.modules.items() if is_blocked(name)}
    baseline = {name: module for name, module in sys.modules.items() if not is_blocked(name)}
    base_builtins = dict(builtins.__dict__)
    base_sys = {name: getattr(sys, name) for name in ("excepthook", "displayhook", "recursionlimit", "unraisablehook") if hasattr(sys, name)}
    base_recursion = sys.getrecursionlimit()
    base_path = [p for p in sys.path if p not in ("", home)]
    base_meta = [f for f in sys.meta_path if "Js" not in type(f).__name__ and "Js" not in getattr(f, "__name__", "")]
    base_hooks = list(sys.path_hooks)
    base_env = dict(os.environ)
    base_filters = list(warnings.filters)

    # A program may close or redirect 0, 1 and 2 (open(0) closes it when done); each run gets them back.
    saved_fds = [os.dup(fd) for fd in (0, 1, 2)]

    # Modules whose contents a program could change and the next run would see. The import system,
    # warnings, streams and the like keep their own state and are left alone.
    keep = ("sys", "builtins", "importlib", "_", "encodings", "codecs", "io", "warnings", "linecache", "threading", "atexit", "gc", "asyncio")
    base_dicts = [(module, dict(module.__dict__)) for name, module in baseline.items()
                  if name != "__main__" and not name.startswith(keep) and hasattr(module, "__dict__")]

    def clean(folder):
        for entry in os.listdir(folder):
            path = os.path.join(folder, entry)
            if os.path.isdir(path) and not os.path.islink(path):
                clean(path)
                os.rmdir(path)
            else:
                os.remove(path)

    def reset():
        for name in [n for n in sys.modules if n not in baseline]:
            del sys.modules[name]
        sys.modules.update(baseline)
        for module, original in base_dicts:
            current = module.__dict__
            if len(current) != len(original) or any(current.get(k, current) is not v for k, v in original.items()):
                for key in [k for k in current if k not in original]:
                    del current[key]
                current.update(original)
        for fd, saved in enumerate(saved_fds):
            os.dup2(saved, fd)
        for name in [n for n in builtins.__dict__ if n not in base_builtins]:
            del builtins.__dict__[name]
        builtins.__dict__.update(base_builtins)
        for name, value in base_sys.items():
            if name != "recursionlimit":
                setattr(sys, name, value)
        sys.excepthook = sys.__excepthook__
        sys.setrecursionlimit(base_recursion)
        sys.path[:] = base_path
        sys.path_hooks[:] = base_hooks
        sys.path_importer_cache.clear()
        os.environ.clear()
        os.environ.update(base_env)
        warnings.filters[:] = base_filters
        warnings._filters_mutated() if hasattr(warnings, "_filters_mutated") else None
        atexit._clear()

    def use_blocking_event_loop():
        # Pyodide's loop hands control to the browser, so asyncio.run() would not wait. This one is
        # CPython's own loop with a selector that only sleeps (there are no sockets here anyway).
        import asyncio, time
        from asyncio import base_events, events

        class Sleeper:
            def select(self, timeout=None):
                time.sleep(3600 if timeout is None else max(timeout, 0))
                return []

            def close(self):
                pass

        class Loop(base_events.BaseEventLoop):
            def __init__(self):
                super().__init__()
                self._selector = Sleeper()

            def _process_events(self, events):
                pass

            def _write_to_self(self):
                pass

            def close(self):
                if not self.is_closed():
                    super().close()

        events._set_running_loop(None)
        with warnings.catch_warnings():
            warnings.simplefilter("ignore", DeprecationWarning)
            # Python 3.14 renamed the policy classes and setter with a leading underscore.
            base = getattr(events, "_BaseDefaultEventLoopPolicy", None) or events.BaseDefaultEventLoopPolicy
            policy = type("Policy", (base,), {"_loop_factory": Loop, "new_event_loop": lambda self: Loop()})
            setter = getattr(events, "_set_event_loop_policy", None) or events.set_event_loop_policy
            setter(policy())

    def open_streams():
        stdin = io.TextIOWrapper(io.BufferedReader(io.FileIO(0, "r", closefd=False)), encoding="utf-8", errors="strict")
        stdout = io.TextIOWrapper(io.BufferedWriter(io.FileIO(1, "w", closefd=False)), encoding="utf-8", errors="strict")
        stderr = io.TextIOWrapper(io.BufferedWriter(io.FileIO(2, "w", closefd=False)), encoding="utf-8",
                                  errors="backslashreplace", line_buffering=True)
        for stream, name, mode in ((stdin, "<stdin>", "r"), (stdout, "<stdout>", "w"), (stderr, "<stderr>", "w")):
            stream.buffer.raw.name = name
            stream.mode = mode
        sys.stdin = sys.__stdin__ = stdin
        sys.stdout = sys.__stdout__ = stdout
        sys.stderr = sys.__stderr__ = stderr

    def trim(exception, seen):
        # Drop this file's frames and import machinery from tracebacks, including chained ones.
        if exception is None or id(exception) in seen:
            return
        seen.add(id(exception))
        frames = []
        tb = exception.__traceback__
        while tb is not None:
            filename = tb.tb_frame.f_code.co_filename
            if filename != own_file and not filename.startswith("<frozen importlib"):
                frames.append(tb)
            tb = tb.tb_next
        head = None
        for tb in reversed(frames):
            head = types.TracebackType(head, tb.tb_frame, tb.tb_lasti, tb.tb_lineno)
        exception.__traceback__ = head
        trim(exception.__cause__, seen)
        trim(exception.__context__, seen)
        for child in getattr(exception, "exceptions", None) or ():
            if isinstance(child, BaseException):
                trim(child, seen)

    def report(exception):
        trim(exception, set())
        sys.excepthook(type(exception), exception, exception.__traceback__)

    def exit_code(stop):
        code = stop.code
        if code is None:
            return 0
        if isinstance(code, int):
            return code & 0xFF
        print(code, file=sys.stderr)
        return 1

    def flush():
        for stream in (sys.stdout, sys.stderr, sys.__stdout__, sys.__stderr__):
            try:
                stream.flush()
            except Exception:
                pass

    def run(files_json, fresh_folder):
        files = json.loads(files_json)
        os.makedirs(home, exist_ok=True)
        os.chdir(home)
        if fresh_folder:
            clean(home)
        path = home + "/main.py"
        for source in files:
            with open(home + "/" + source["name"], "w", encoding="utf-8", errors="surrogatepass", newline="") as file:
                file.write(source["content"])

        reset()
        for name in hidden:
            sys.modules.pop(name, None)
        sys.meta_path[:] = [Blocker(), *base_meta]
        open_streams()
        sys.argv = ["main.py"]
        # So that the program can import its own other files, without leaving .pyc files among them.
        sys.path.insert(0, home)
        sys.dont_write_bytecode = True
        linecache.clearcache()
        if "exit" not in builtins.__dict__ or "quit" not in builtins.__dict__:
            def leave(status=None):
                raise SystemExit(status)
            builtins.exit = builtins.quit = leave
        main = types.ModuleType("__main__")
        main.__dict__.update(__file__=path, __builtins__=builtins, __cached__=None)
        sys.modules["__main__"] = main

        status = 0
        try:
            if any("asyncio" in source["content"] for source in files):
                use_blocking_event_loop()
                for name in hidden:
                    sys.modules.pop(name, None)
            try:
                with open(path, "rb") as file:
                    source = file.read()
                exec(compile(source, path, "exec", dont_inherit=True), main.__dict__)
            except SystemExit as stop:
                status = exit_code(stop)
            except BaseException as exception:
                status = 1
                report(exception)
            try:
                atexit._run_exitfuncs()
                main.__dict__.clear()
                gc.collect()
            except BaseException as exception:
                report(exception)
        except RecursionError:
            # Too deep even to print the traceback.
            status = 1
            os.write(2, b"RecursionError: maximum recursion depth exceeded\n")
        finally:
            flush()
            for name, module in hidden.items():
                sys.modules[name] = module
        return status

    own_file = run.__code__.co_filename
    return run


_codequest_run = _make_runner()
del _make_runner
