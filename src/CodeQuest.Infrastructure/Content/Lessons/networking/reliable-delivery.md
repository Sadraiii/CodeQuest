## Numbered bytes

TCP gives every byte a **sequence number**. A segment says where its first byte belongs, so the receiver can rebuild the stream even when segments arrive out of order.

```python
segments = {7: "world", 1: "hello "}
print("".join(segments[n] for n in sorted(segments)))   # hello world
```

?> What does a segment's sequence number point to?
+ The position of its first byte in the stream
- The number of the router
- The time it was sent
hint: It is about the data, not the clock.
why: Positions let the receiver order the pieces and spot gaps.

## Acknowledgements

The receiver answers with an **ACK number**: the next byte it is waiting for. It means "I have everything before this". If a segment is lost, the ACK stays stuck at the gap, and the sender **retransmits** when no acknowledgement comes in time, or after several repeats of the same one.

?> Bytes 1–100 and 201–300 have arrived. What ACK number does the receiver send?
+ 101
- 301
- 201
hint: The next byte it still needs.
why: Everything up to 100 is there, so it asks for 101.

## Not too fast

The receiver says how much room it has, the **window**, so a fast sender cannot drown a slow reader. TCP also slows down when the network is crowded. That is **congestion control**.

?> What does the receive window protect?
+ A receiver that reads more slowly than the sender sends
- The password
- The router's routing table
hint: It is about buffer space.
why: The sender may only have that many unacknowledged bytes on the way.
