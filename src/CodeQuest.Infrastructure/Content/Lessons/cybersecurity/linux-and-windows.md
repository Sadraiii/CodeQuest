## Users and groups

Both systems decide what you may do from **who you are**: your user account and the groups it belongs to.

Linux has one account with full control, `root` (user ID 0). Ordinary users borrow that power for single commands with `sudo`.

```text
id                  your user ID and groups
sudo -l             what you may run with sudo
```

Windows has local users, domain users and groups such as `Administrators`. An administrator normally runs with reduced rights until a User Account Control prompt raises them. Services can run as `SYSTEM`, which has very wide rights on the machine.

```text
whoami /groups      your groups
net localgroup Administrators
```

The principle of **least privilege**: give each person and program only the rights the job needs. Then a mistake or a break-in can only reach that far.

?> A web app is taken over by an attacker. Which setup limits the damage most?
- It runs as `root` so that nothing fails with permission errors
- It runs as your own administrator account
+ It runs as its own account that can only read its files and write its data
- It runs as `SYSTEM` behind a firewall
hint: After a break-in, the attacker has the rights of the program they took over.
why: A dedicated low-privilege account leaves the attacker able to do only what the app itself could do.

## File permissions

`ls -l` on Linux shows who may do what with a file:

```text
-rw-r-----  1 webapp devs  512  config.env
```

After the first character (the file type) come three groups of `r` (read), `w` (write) and `x` (execute): for the **owner** (`webapp`), the **group** (`devs`) and **everyone else**. Here the owner reads and writes, the group reads, and others get nothing.

The same as numbers, with read 4, write 2 and execute 1:

```text
chmod 640 config.env
```

Windows uses **access control lists**: a list of entries that allow or deny rights to users and groups, usually inherited from the folder above.

```text
icacls config.env
```

In the output, `(F)` means full access, `(M)` modify, `(R)` read, and `(I)` marks an inherited entry.

?> What does `chmod 604 report.txt` let a user do who is neither the owner nor in the file's group?
- Nothing
+ Read the file
- Read and write the file
- Execute the file
hint: Each digit is for one of the three groups, in a fixed order. Break the last digit into 4, 2 and 1.
why: The last digit is for everyone else, and 4 is read only.

## Processes

A **process** is a running program. It has a process ID and it runs as some user, with that user's rights.

```text
ps aux                                   (Linux)
Get-Process                              (Windows PowerShell)
Get-Process -IncludeUserName             (Windows, in an elevated prompt)
```

In `ps aux` the first column is the user and the second the process ID. When you look at an unfamiliar machine, two questions pay off: which processes run with high rights, and which of them take input from others, for example over the network.

To tie a listening port to a process:

```text
sudo ss -tlnp
Get-NetTCPConnection -State Listen | Select-Object LocalPort, OwningProcess
```

?> Why is a network service running as `root` a bigger risk than the same service running as its own user?
- It listens on more ports
- Its traffic cannot be encrypted
+ A flaw in it gives the attacker control of the whole machine
- It uses more memory
hint: Think about what an attacker inherits from the process.
why: Code that runs through a flaw runs as the process's user. As `root` that means everything.

## Services

A **service** is a program the system starts and keeps running in the background, without anyone logged in. On Linux most distributions manage them with `systemd`, where they are also called units.

```text
systemctl status ssh
systemctl list-units --type=service --state=running
sudo systemctl disable --now ssh       (stop it and do not start it at boot)
```

On Windows:

```text
Get-Service
Get-CimInstance Win32_Service | Select-Object Name, State, StartName
```

`StartName` is the account the service runs as.

Try the disable command only in a lab VM. A service you do not need is attack surface you can remove, and one that writable files or weak permissions let an ordinary user change is a way to gain that service's rights.

?> A service runs as `SYSTEM` and any user can replace its program file. What is the problem?
- The service will use too much disk space
- Windows cannot start programs that users may write to
+ An ordinary user can put their own program there and have it run as `SYSTEM`
- The service stops being listed by `Get-Service`
hint: Follow what happens the next time the service starts.
why: The system runs whatever is in that file with the service's account, so write access to the file amounts to that account's rights.
