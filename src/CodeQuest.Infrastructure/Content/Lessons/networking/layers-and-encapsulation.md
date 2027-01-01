## Letters inside letters

A network splits its work into **layers**. Each layer does one job and trusts the layer below to carry its data. The Internet model is often drawn with four: **application** (HTTP, DNS), **transport** (TCP, UDP), **internet** (IP) and **link** (Ethernet, Wi-Fi).

?> Which layer do IP addresses belong to?
- Application
- Transport
+ Internet
- Link
hint: It moves packets between networks.
why: IP is the internet layer. It gets packets from one network to another.

## Wrapping it up

On the way out, each layer adds its own **header** in front of what it got from above. This is **encapsulation**. TCP's piece is called a **segment**, IP's a **packet** and Ethernet's a **frame**.

```python
message = "GET /"
segment = "TCP|" + message
packet = "IP|" + segment
frame = "ETH|" + packet
print(frame)   # ETH|IP|TCP|GET /
```

?> When sending, which header ends up outermost?
- The TCP header
+ The Ethernet header
- The HTTP header
hint: The last layer to add one.
why: The link layer wraps last, so its header is first on the wire.

## Unwrapping

The receiver does the reverse. Each layer reads its own header, strips it off and hands the rest up. A router only needs to look as far as the IP header to decide where the packet goes next.

```python
frame = "ETH|IP|TCP|GET /"
layers = frame.split("|")
print(layers[-1])   # GET /
```

?> What does a layer do with the data inside its header?
+ Passes it up without needing to understand it
- Rewrites it in its own format
- Throws it away
hint: Each layer has one job.
why: A layer treats what it carries as plain cargo.
