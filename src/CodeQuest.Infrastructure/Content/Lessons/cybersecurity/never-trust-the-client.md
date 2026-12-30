## What happens when you open a page

Two programs talk to each other. The **client** (your browser) asks for something. The **server** (a program on another computer) decides what to send back.

When you open `https://shop.example/`:

1. DNS turns the name `shop.example` into an IP address, which identifies a machine on the network.
2. The client opens a TCP connection to a **port** on that address. The port picks out one program on the machine. HTTPS usually uses port 443.
3. TLS encrypts the connection, and the client checks the server's certificate.
4. The client sends an HTTP **request**, and the server answers with a **response**.

```text
POST /order HTTP/1.1
Host: shop.example
Content-Type: application/x-www-form-urlencoded
Content-Length: 22

item=laptop&quantity=1
```

TLS protects data while it travels. It stops someone on the way from reading or changing it. It says nothing about whether the sender put honest values in.

?> What does a port number add to an IP address?
- It encrypts the data sent to that address
- It names the computer on the local network
+ It picks which program on that machine should get the connection
- It proves the server is who it claims to be
hint: One machine can run a web server and a mail server at the same time, on the same address.
why: The IP address gets the traffic to the machine, and the port gets it to one listening program there.

## The client can send anything

Your browser is only one possible client. A request is just text, and anyone can write it by hand, change it in the browser's developer tools or send it from a script.

So hidden fields, disabled buttons, `max="5"` on an input and JavaScript checks help honest users and stop nobody else. They run on the client's side, where the user is in charge.

Four words you will keep meeting:

| Term | Meaning |
|---|---|
| Trust boundary | The line where data passes from something you do not control to something you do, such as from browser to server |
| Attack surface | Every place where someone can send input to the system |
| Vulnerability | A weakness that lets someone do what they should not |
| Exploit | The steps or code that use a vulnerability |

The rule for this whole track: every security decision is made on the server.

?> A shop uses HTTPS everywhere. Does that stop a customer from ordering a $1200 laptop for $1?
- Yes, TLS rejects requests that were edited
- Yes, as long as the certificate is valid
+ No, the customer is one end of the encrypted connection and chooses what goes into it
- No, because HTTPS only encrypts the server's responses
hint: Think about who holds the key to their own end of the connection.
why: TLS protects the path between client and server. The customer is the client, so the altered price is encrypted and delivered faithfully.

## A leave request that trusts the browser

An internal app for leave requests hides the Approve button from ordinary staff. The page sends a field called `isManager`, and the server believes it:

```javascript
// Vulnerable: the client says who it is
app.post("/leave/approve", (req, res) => {
  if (req.body.isManager === "true") {
    approveLeave(req.body.requestId);
    return res.send("Approved");
  }
  res.status(403).send("Not allowed");
});
```

Anyone who can reach the app can add `isManager=true` to a request. Hiding the button changed nothing.

```javascript
// Fixed: the server looks up what it already knows
app.post("/leave/approve", requireLogin, (req, res) => {
  const user = findUser(req.session.userId);
  const leave = findLeave(req.body.requestId);
  if (!leave || leave.managerId !== user.id) {
    return res.status(403).send("Not allowed");
  }
  approveLeave(leave.id);
  res.send("Approved");
});
```

The identity now comes from the session, which the server created at login. The fix also checks that this user is the manager for **this** request. Being a manager of some other team is not enough.

To look for this kind of flaw in a system you are allowed to test, list every value the client sends and ask of each one: what if this were a lie, and would the server notice?

?> An expense app receives these four values from the browser. Which is the most dangerous to use without checking it on the server?
- The free-text description of the expense
+ An `approvalLimit` that decides how much the user may approve
- The colour theme the user picked
- The page number of the expense list
hint: Ask what someone gains by lying about each value.
why: A limit sent by the client is a security decision made by the client. The server should read the limit from its own records.

## Set up the practice shop

You will now attack a small shop that is broken on purpose. It runs on your own computer and listens only on `127.0.0.1`, so no other machine can reach it. Do this part on a computer with Python installed. A phone can't run the shop.

1. [Download shop.py](/labs/shop.py) and save it in an empty folder.
2. Open a terminal in that folder and run `python shop.py` (on Linux or macOS it may be `python3 shop.py`).
3. Open `http://127.0.0.1:8000` in your browser.
4. Stop it with Ctrl+C when you are done. Never make it reachable from a network.

Start by buying one laptop the normal way. Press F12, open the **Network** tab, order, then click the `order` request and read its payload. That is exactly what your browser told the server.

This is your lab, which is why you may attack it. Working for a company does not give you permission to test its systems. That takes written permission that names the systems, the dates and the methods.

?> Where can you see the values your browser actually sent with an order?
- In the page's visible text
- In the server's certificate
+ In the request's payload in the Network tab
- In the browser's bookmarks
hint: You want the request itself, not what the page chose to show you.
why: The Network tab lists each request the browser made, with its headers and the body it sent.

## Break the practice shop

Your tasks:

1. Get the shop to accept a laptop order for $1, without editing `shop.py`.
2. Find a second, different flaw in how orders are handled.
3. Fix both in `shop.py`, restart it and repeat your attacks to prove that they now fail.

Then write your first finding, in five lines:

```text
Title:
What is wrong:
Steps to reproduce:
Business impact:
Recommended fix:
```

Work on it for 20 minutes before you read the hints below. Take them one at a time.

**Hint 1.** Compare the fields your browser sent with the fields you can see on the page.

**Hint 2.** You can send a form without a browser. In PowerShell use `curl.exe`, on Linux or macOS use `curl`. Replace the names, values and path with the ones you saw:

```text
curl.exe -d "name=value&other=value" http://127.0.0.1:8000/path
```

**Hint 3.** The page limits one of the fields. Does the server?

?> You changed the page so the field is read-only, and nothing else. Is the flaw fixed?
- Yes, the browser can no longer send another value
+ No, the server still accepts whatever a request says
- Yes, as long as the shop also uses HTTPS
hint: Think about which side of the trust boundary your change is on.
why: A request can be written by hand, so only a check on the server stops it.
