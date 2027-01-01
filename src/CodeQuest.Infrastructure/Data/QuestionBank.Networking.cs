using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> Networking() => new()
    {
        ["networking/layers-and-encapsulation"] = Q(
            "A web page is sent over Ethernet. Which order are the headers in, from the outside in?",
            null,
            ["Ethernet, IP, TCP, HTTP", "HTTP, TCP, IP, Ethernet", "IP, Ethernet, TCP, HTTP", "TCP, IP, HTTP, Ethernet"], 0,
            "The layer that adds its header last is on the outside.",
            "The application data is wrapped by TCP, then IP, then Ethernet, so Ethernet is outermost."),
        ["networking/bits-and-addresses"] = Q(
            "What is the binary form of the octet 192?",
            null,
            ["11000000", "10000001", "11111100", "00000011"], 0,
            "192 is 128 plus 64.",
            "The two highest bits are worth 128 and 64, which add up to 192."),
        ["networking/subnets-and-cidr"] = Q(
            "What is the broadcast address of 192.168.10.0/26?",
            null,
            ["192.168.10.63", "192.168.10.255", "192.168.10.64", "192.168.10.26"], 0,
            "A /26 leaves 6 host bits.",
            "6 host bits make a block of 64 addresses, 0 to 63, and the last one is the broadcast address."),
        ["networking/subnetting-a-network"] = Q(
            "A team needs 100 hosts. What is the smallest block that fits?",
            null,
            ["/25", "/24", "/26", "/28"], 0,
            "Count the addresses in each block and take away two.",
            "A /25 has 128 addresses, 126 usable. A /26 has only 62."),
        ["networking/ethernet-and-arp"] = Q(
            "How does a switch fill in its address table?",
            null,
            ["From the source address of frames that arrive", "From a list an administrator must type in", "From the destination address of frames that arrive", "By asking the DNS server"], 0,
            "A frame proves where its sender is.",
            "The port a frame arrives on is where its source lives, so the switch records the source."),
        ["networking/routing"] = Q(
            "A router has routes for 172.16.0.0/12, 172.16.4.0/22 and 0.0.0.0/0. Which does a packet for 172.16.5.9 use?",
            null,
            ["172.16.4.0/22", "172.16.0.0/12", "0.0.0.0/0", "All three, one after another"], 0,
            "All three match. Which is the most specific?",
            "172.16.4.0/22 covers 172.16.4.0 to 172.16.7.255 and has the longest prefix."),
        ["networking/ipv6"] = Q(
            "Why may `::` appear only once in an IPv6 address?",
            null,
            ["With two, you could not tell how many zeros each one replaces", "It takes too much memory", "Routers only read the first one", "It would make the address 256 bits"], 0,
            "`::` stands for \"as many zero groups as needed\".",
            "The reader fills `::` with whatever makes eight groups, which only works when there is one."),
        ["networking/udp-and-ports"] = Q(
            "Which of these does UDP do?",
            null,
            ["Delivers a datagram to a port, with no promise it arrives", "Resends lost data until it is confirmed", "Puts data back in the right order", "Opens a connection before sending"], 0,
            "UDP's header has only ports, length and checksum.",
            "UDP adds ports and a checksum to IP and nothing more."),
        ["networking/tcp-connections"] = Q(
            "What is the order of the TCP three-way handshake?",
            null,
            ["SYN, SYN-ACK, ACK", "ACK, SYN, SYN-ACK", "SYN, ACK, FIN", "SYN-ACK, SYN, ACK"], 0,
            "The client asks, the server agrees, the client confirms.",
            "SYN opens, SYN-ACK accepts and asks back, and ACK confirms."),
        ["networking/reliable-delivery"] = Q(
            "A sender gets no acknowledgement for a segment in time. What does TCP do?",
            null,
            ["Sends the data again", "Skips it and carries on", "Closes the computer's network card", "Switches to IPv6"], 0,
            "TCP promises that the stream arrives whole.",
            "Retransmission is how TCP makes good on lost segments."),
        ["networking/dns"] = Q(
            "What does a CNAME record do?",
            null,
            ["Says that one name is another name for a second one", "Gives a name's IPv4 address", "Names the mail server", "Sets how long records are kept"], 0,
            "The C stands for canonical.",
            "A CNAME points an alias at the canonical name, and the lookup continues there."),
        ["networking/dhcp-and-nat"] = Q(
            "Which service normally gives a device its IP address when it joins a network?",
            null,
            ["DHCP", "DNS", "NAT", "ARP"], 0,
            "Its name includes the words \"host configuration\".",
            "DHCP, the Dynamic Host Configuration Protocol, leases addresses and settings."),
        ["networking/troubleshooting"] = Q(
            "A web browser says \"connection refused\". What does that tell you?",
            null,
            ["The machine answered, but nothing accepts connections on that port", "The machine does not exist", "The DNS name could not be found", "Your network cable is unplugged"], 0,
            "Someone had to say no.",
            "A refusal is an answer, so the path works and the port is the problem."),
    };
}
