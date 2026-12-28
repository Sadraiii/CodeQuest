"""Practice shop for CodeQuest's cybersecurity lessons.

WARNING: THIS PROGRAM IS INTENTIONALLY INSECURE.
Run it only on your own computer, to practise finding and fixing its flaws.
It listens on 127.0.0.1 only. Never change that address, and never put it on a
network, behind a proxy or a tunnel, or on a server.

Run:   python shop.py
Open:  http://127.0.0.1:8000
Stop:  Ctrl+C

Standard library only. Orders are not saved and no money is involved.
"""

from html import escape
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs

HOST = "127.0.0.1"
PORT = 8000
MAX_BODY = 4096
OWN_HOSTS = (f"{HOST}:{PORT}", f"localhost:{PORT}")

PRODUCTS = {
    "laptop": ("Laptop", 1200),
    "monitor": ("Monitor", 300),
    "mouse": ("Mouse", 25),
}


def page(body):
    return f"""<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Practice shop</title>
<style>
body {{ font-family: sans-serif; max-width: 34rem; margin: 2rem auto; padding: 0 1rem; }}
form {{ border-top: 1px solid #999; padding: 1rem 0; }}
input[type=number] {{ width: 4rem; }}
</style>
</head>
<body>
<h1>Practice shop</h1>
{body}
</body>
</html>"""


def catalogue():
    forms = []
    for key, (name, price) in PRODUCTS.items():
        forms.append(f"""<form method="post" action="/order">
<h2>{escape(name)}: ${price}</h2>
<input type="hidden" name="item" value="{escape(key)}">
<input type="hidden" name="price" value="{price}">
<label>Quantity <input type="number" name="quantity" value="1" min="1" max="5" required></label>
<button type="submit">Order</button>
</form>""")
    return page("\n".join(forms))


def number(text):
    text = text.strip()
    if len(text) > 12:
        raise ValueError("number too long")
    return int(text)


class Shop(BaseHTTPRequestHandler):
    timeout = 10

    def send_page(self, status, html):
        data = html.encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "text/html; charset=utf-8")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def fail(self, status, message):
        self.send_page(status, page(f'<p>{escape(message)}</p><p><a href="/">Back to the shop</a></p>'))

    def from_elsewhere(self):
        """Refuse other websites open in your browser: by another host name or a cross-site request."""
        origin = self.headers.get("Origin")
        if self.headers.get("Host") in OWN_HOSTS and (
                origin is None or origin in [f"http://{host}" for host in OWN_HOSTS]):
            return False
        self.fail(403, f"Open the shop at http://{HOST}:{PORT} and use it from there.")
        return True

    def do_GET(self):
        if self.from_elsewhere():
            return
        if self.path == "/":
            self.send_page(200, catalogue())
        else:
            self.fail(404, "Page not found.")

    def do_POST(self):
        if self.from_elsewhere():
            return
        if self.path != "/order":
            self.fail(404, "Page not found.")
            return
        try:
            length = int(self.headers.get("Content-Length", ""))
        except ValueError:
            self.fail(411, "The request needs a Content-Length header.")
            return
        if not 0 <= length <= MAX_BODY:
            self.fail(413, "The request is too large.")
            return
        try:
            form = parse_qs(self.rfile.read(length).decode("utf-8"), max_num_fields=20)
            name, _ = PRODUCTS[form["item"][0]]
            price = number(form["price"][0])
            quantity = number(form["quantity"][0])
        except (KeyError, ValueError):
            self.fail(400, "The order is missing a field or has a value that is not a whole number.")
            return
        total = price * quantity
        self.send_page(200, page(
            f"<p>Order accepted: {quantity} x {escape(name)} at ${price}.</p>"
            f"<p><strong>Charged: ${total}</strong></p>"
            '<p><a href="/">Back to the shop</a></p>'))


def main():
    try:
        server = ThreadingHTTPServer((HOST, PORT), Shop)
    except OSError as error:
        raise SystemExit(f"Could not listen on {HOST}:{PORT}: {error}")
    print(f"Practice shop on http://{HOST}:{PORT}  (Ctrl+C to stop)", flush=True)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()


if __name__ == "__main__":
    main()
